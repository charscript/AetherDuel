using System.Collections.Generic;
using System.Linq;

namespace AetherDuel.Core.Combat
{
    public class CombatState
    {
        public List<Unit> Units { get; private set; }
        public int CurrentTurn { get; set; }
        public DeterministicRNG RNG { get; private set; }
        
        // Historial para Replay/Undo
        public List<ICombatCommand> CommandHistory { get; private set; }
        
        // Log de texto para depuración
        public List<string> EventLog { get; private set; }

        public CombatState(int seed, List<Unit> units)
        {
            RNG = new DeterministicRNG(seed);
            Units = units;
            CurrentTurn = 0;
            CommandHistory = new List<ICombatCommand>();
            EventLog = new List<string>();
        }

        public Unit GetUnitById(int id)
        {
            return Units.FirstOrDefault(u => u.Id == id);
        }

        public void LogEvent(string message)
        {
            EventLog.Add($"[Turn {CurrentTurn}] {message}");
        }

        public void RecordCommand(ICombatCommand command)
        {
            CommandHistory.Add(command);
        }
    }
}