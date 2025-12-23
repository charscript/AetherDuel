using System.Collections.Generic;
using System.Linq;

namespace AetherDuel.Core.Combat
{
    public class CombatEngine
    {
        public CombatState State { get; private set; }

        /// <summary>
        /// Inicializa una nueva batalla.
        /// </summary>
        public void InitializeBattle(int seed, List<Unit> participatingUnits)
        {
            State = new CombatState(seed, participatingUnits);
            State.LogEvent("Battle Initialized.");
        }

        /// <summary>
        /// Procesa un comando (Acción de un jugador o IA).
        /// </summary>
        public void ProcessCommand(ICombatCommand command)
        {
            command.Execute(State);
        }

        /// <summary>
        /// Simula el paso del tiempo hasta que una unidad tenga turno (CTB System).
        /// </summary>
        /// <returns>La unidad que debe actuar ahora.</returns>
        public Unit TickUntilNextTurn()
        {
            // Bucle de seguridad para evitar cuelgues infinitos si nadie gana velocidad
            int safetyCounter = 0;
            while (safetyCounter < 10000) 
            {
                // 1. Revisar si alguien ya llenó la barra (>= 100)
                var readyUnit = State.Units
                    .Where(u => u.IsAlive && u.ActionGauge >= 100f)
                    .OrderByDescending(u => u.ActionGauge) // El que tenga más, va primero
                    .FirstOrDefault();

                if (readyUnit != null)
                {
                    return readyUnit;
                }

                // 2. Si nadie está listo, avanzamos el "tick" para todos
                foreach (var unit in State.Units)
                {
                    if (!unit.IsAlive) continue;

                    // Fórmula de velocidad CTB: Base + (DEX * Factor)
                    float speed = 5f + (unit.BaseStats.DEX * 0.5f); 
                    unit.ActionGauge += speed;
                }

                safetyCounter++;
            }

            State.LogEvent("ERROR: No valid unit found after 10000 ticks.");
            return null;
        }

        /// <summary>
        /// Finaliza el turno de la unidad actual, consumiendo su barra de acción.
        /// </summary>
        public void EndTurn(Unit unit)
        {
            if (unit != null)
            {
                unit.ActionGauge -= 100f;
                State.CurrentTurn++;
            }
        }
    }
}