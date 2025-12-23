using UnityEngine;
using AetherDuel.Core.Combat;

namespace AetherDuel.View.Data
{
    [CreateAssetMenu(fileName = "NewUnitConfig", menuName = "AetherDuel/Unit Config")]
    public class UnitConfig : ScriptableObject
    {
        [Header("Identity")]
        public int UnitId;
        public string UnitName;
        
        [Header("Base Stats")]
        [Tooltip("Strength (Physical Attack)")]
        public int STR;
        [Tooltip("Dexterity (Speed/Accuracy)")]
        public int DEX;
        [Tooltip("Technique (Crit/Effects)")]
        public int TEC;
        [Tooltip("Support (Magic/Heal)")]
        public int SUP;
        [Tooltip("Constitution (Defense/HP)")]
        public int CON;
        [Tooltip("Focus (Magic Def/MP)")]
        public int FOC;

        [Header("Vitals")]
        public int MaxHP;
        public int MaxMP;

        [Header("Visuals")]
        public GameObject UnitPrefab; // El modelo 3D o Sprite Prefab de esta unidad

        /// <summary>
        /// Convierte esta configuración de Unity en una estructura Stats pura del Core.
        /// </summary>
        public Stats GetStats()
        {
            return new Stats(STR, DEX, TEC, SUP, CON, FOC);
        }
    }
}