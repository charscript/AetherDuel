namespace AetherDuel.Core.Combat
{
    public class Unit
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public Stats BaseStats { get; private set; }
        public int MaxHP { get; private set; }
        public int MaxMP { get; private set; }
        
        // Estado mutable
        public int CurrentHP { get; set; }
        public int CurrentMP { get; set; }
        public float ActionGauge { get; set; } // 0 a 100+ para sistema CTB

        public Unit(int id, string name, Stats baseStats, int maxHP, int maxMP)
        {
            Id = id;
            Name = name;
            BaseStats = baseStats;
            MaxHP = maxHP;
            MaxMP = maxMP;
            CurrentHP = maxHP;
            CurrentMP = maxMP;
            ActionGauge = 0f;
        }

        public bool IsAlive => CurrentHP > 0;
    }
}