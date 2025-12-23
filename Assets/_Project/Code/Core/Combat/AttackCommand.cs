namespace AetherDuel.Core.Combat
{
    public class AttackCommand : ICombatCommand
    {
        private readonly int _attackerId;
        private readonly int _targetId;
        
        // Estado guardado para Undo
        private int _damageDealt;
        private Unit _targetUnit;
        private bool _wasExecuted;

        public AttackCommand(int attackerId, int targetId)
        {
            _attackerId = attackerId;
            _targetId = targetId;
        }

        public void Execute(CombatState state)
        {
            var attacker = state.GetUnitById(_attackerId);
            _targetUnit = state.GetUnitById(_targetId);

            if (attacker == null || _targetUnit == null) return;

            // Cálculo básico de daño: Fuerza * 4 (Arbitrario para ejemplo) vs Defensa (CON)
            int rawPower = attacker.BaseStats.STR * 4;
            int defense = _targetUnit.BaseStats.CON;

            _damageDealt = DamageFormulas.CalculateDamage(rawPower, defense);

            // Aplicar daño
            _targetUnit.CurrentHP -= _damageDealt;
            if (_targetUnit.CurrentHP < 0) _targetUnit.CurrentHP = 0;

            _wasExecuted = true;

            // Registrar en el log
            state.LogEvent($"{attacker.Name} attacks {_targetUnit.Name} for {_damageDealt} damage! (HP: {_targetUnit.CurrentHP})");
            state.RecordCommand(this);
        }

        public void Undo()
        {
            if (!_wasExecuted || _targetUnit == null) return;

            // Revertir daño
            _targetUnit.CurrentHP += _damageDealt;
            _wasExecuted = false;
        }
    }
}