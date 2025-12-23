using AetherDuel.Core.Combat;
using AetherDuel.View.Data;

namespace AetherDuel.View.Factories
{
    public class UnitFactory
    {
        public Unit CreateUnit(UnitConfig config)
        {
            var stats = config.GetStats();
            return new Unit(
                config.UnitId,
                config.UnitName,
                stats,
                config.MaxHP,
                config.MaxMP
            );
        }
    }
}