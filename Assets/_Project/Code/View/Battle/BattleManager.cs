using UnityEngine;
using VContainer;
using AetherDuel.Core.Combat;
using AetherDuel.View.Data;
using AetherDuel.View.Factories;
using AetherDuel.View.Visuals; // Añadido para CameraShake y otros visuales
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.IO;

namespace AetherDuel.View.Battle
{
    public class BattleManager : MonoBehaviour
    {
        [Inject] private readonly CombatEngine _combatEngine;
        [Inject] private readonly UnitFactory _unitFactory;

        [Header("Battle Configuration")]
        [SerializeField] private UnitConfig _heroConfig;
        [SerializeField] private UnitConfig _enemyConfig;

        [Header("Spawn Points")]
        [SerializeField] private Transform _heroSpawnPoint;
        [SerializeField] private Transform _enemySpawnPoint;
        
        private bool _battleStarted = false;
        private string _logPath;
        
        // Mantener referencia a las vistas creadas
        private List<UnitView> _spawnedViews = new List<UnitView>();

        private void Awake()
        {
            _logPath = Path.Combine(Application.dataPath, "../CombatLog.txt");
            if (File.Exists(_logPath)) File.Delete(_logPath);
            File.WriteAllText(_logPath, "--- INICIO DE COMBATE (Data Driven) ---\n");
        }


        private void LogToFile(string message)
        {
            File.AppendAllText(_logPath, message + "\n");
        }

        private void Start()
        {
            if (_heroConfig == null || _enemyConfig == null || _heroSpawnPoint == null || _enemySpawnPoint == null)
            {
                Debug.LogError("FALTAN CONFIGURACIONES: Asigna UnitConfigs y SpawnPoints en el Inspector.");
                return;
            }

            // 1. Logic Creation
            var hero = _unitFactory.CreateUnit(_heroConfig);
            var monster = _unitFactory.CreateUnit(_enemyConfig);
            var units = new List<Unit> { hero, monster };

            // 2. Visual Creation
            SpawnUnit(_heroConfig.UnitPrefab, hero, _heroSpawnPoint);
            SpawnUnit(_enemyConfig.UnitPrefab, monster, _enemySpawnPoint);

            // 3. Init Engine
            _combatEngine.InitializeBattle(seed: 12345, participatingUnits: units);
            _battleStarted = true;

            string startMsg = $"Batalla Iniciada: {hero.Name} vs {monster.Name}";
            Debug.Log($"<color=green>{startMsg}</color>");
            LogToFile(startMsg);
        }

        private void SpawnUnit(GameObject prefab, Unit unit, Transform spawnPoint)
        {
            if (prefab == null) 
            {
                Debug.LogWarning($"La unidad {unit.Name} no tiene Prefab asignado.");
                return;
            }

            GameObject instance = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            var view = instance.GetComponent<UnitView>();
            
            if (view == null) view = instance.AddComponent<UnitView>();
            
            view.Initialize(unit);
            _spawnedViews.Add(view);
        }

        private bool _isProcessingTurn = false;

        private void Update()
        {
            if (!_battleStarted || _isProcessingTurn) return;

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StartCoroutine(ProcessNextTurnRoutine());
            }
        }

        private IEnumerator ProcessNextTurnRoutine()
        {
            _isProcessingTurn = true;

            var activeUnit = _combatEngine.TickUntilNextTurn();
            if (activeUnit == null) 
            {
                _isProcessingTurn = false;
                yield break;
            }

            int targetId = (activeUnit.Id == 1) ? 2 : 1;
            var targetUnit = _combatEngine.State.GetUnitById(targetId);
            
            var attackerView = _spawnedViews.Find(v => v.Unit.Id == activeUnit.Id);
            var targetView = _spawnedViews.Find(v => v.Unit.Id == targetId);

            // 1. Iniciar Animación de Ataque
            yield return attackerView.PlayAttackSequence(targetView, () => {
                // Esto se ejecuta en el momento del impacto
                int hpBefore = targetUnit.CurrentHP;
                var attackCmd = new AttackCommand(activeUnit.Id, targetId);
                _combatEngine.ProcessCommand(attackCmd);
                
                int damageTaken = hpBefore - targetUnit.CurrentHP;
                if (damageTaken > 0)
                {
                    targetView.ShowDamage(damageTaken);
                    // ¡Temblor de pantalla! (Aumentado a 0.5f para que se note bien)
                    if (CameraShake.Instance != null) 
                    {
                        CameraShake.Instance.Shake(0.2f, 0.5f);
                    }
                    else
                    {
                        Debug.LogWarning("CameraShake.Instance es NULL. ¿Has añadido el script a la Main Camera?");
                    }
                }
            });

            // Esperar un poquito después de volver
            yield return new WaitForSeconds(0.2f);

            _combatEngine.EndTurn(activeUnit);
            
            if (!targetUnit.IsAlive)
            {
                Debug.Log($"<color=red>☠ {targetUnit.Name} ha sido derrotado!</color>");
                _battleStarted = false;
            }

            _isProcessingTurn = false;
        }
    }
}