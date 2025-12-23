namespace AetherDuel.Core.Combat
{
    [System.Serializable]
    public struct Stats
    {
        public int STR; // Strength (Fuerza física)
        public int DEX; // Dexterity (Velocidad de turno / Precisión)
        public int TEC; // Technique (Probabilidad de crítico / Efectos)
        public int SUP; // Support (Poder mágico / Curación)
        public int CON; // Constitution (Defensa física / HP máx)
        public int FOC; // Focus (Defensa mágica / MP máx)

        public Stats(int str, int dex, int tec, int sup, int con, int foc)
        {
            STR = str;
            DEX = dex;
            TEC = tec;
            SUP = sup;
            CON = con;
            FOC = foc;
        }

        public static Stats Zero => new Stats(0, 0, 0, 0, 0, 0);

        public static Stats operator +(Stats a, Stats b)
        {
            return new Stats(
                a.STR + b.STR,
                a.DEX + b.DEX,
                a.TEC + b.TEC,
                a.SUP + b.SUP,
                a.CON + b.CON,
                a.FOC + b.FOC
            );
        }
    }
}