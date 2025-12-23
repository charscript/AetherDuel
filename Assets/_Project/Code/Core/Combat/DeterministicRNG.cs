using System;

namespace AetherDuel.Core.Combat
{
    /// <summary>
    /// Envoltorio determinista para System.Random.
    /// Permite reproducir combates exactamente iguales usando la misma semilla.
    /// </summary>
    public class DeterministicRNG
    {
        private readonly Random _random;

        public DeterministicRNG(int seed)
        {
            _random = new Random(seed);
        }

        public int Next() => _random.Next();
        public int Next(int max) => _random.Next(max);
        public int Next(int min, int max) => _random.Next(min, max);
        public double NextDouble() => _random.NextDouble();
    }
}