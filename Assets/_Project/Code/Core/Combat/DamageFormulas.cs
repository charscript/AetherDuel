namespace AetherDuel.Core.Combat
{
    public static class DamageFormulas
    {
        public static int CalculateDamage(int baseDamage, int defense)
        {
            // Fórmula: DañoBase * (100 / (100 + Defensa))
            // Usamos float para la división y luego casteamos a int para evitar pérdida de precisión prematura
            float mitigationFactor = 100f / (100f + defense);
            int finalDamage = (int)(baseDamage * mitigationFactor);

            // Asegurar que al menos hace 1 de daño si golpea
            return finalDamage > 0 ? finalDamage : 1;
        }
    }
}