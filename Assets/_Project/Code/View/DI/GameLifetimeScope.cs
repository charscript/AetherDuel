using VContainer;
using VContainer.Unity;
using UnityEngine;
using AetherDuel.View.Battle;

namespace AetherDuel.View.DI
{
    public class GameLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // 1. Registrar el Motor de Combate (Core)
            builder.Register<AetherDuel.Core.Combat.CombatEngine>(Lifetime.Singleton);

            // 2. Registrar la Fábrica de Unidades
            builder.Register<AetherDuel.View.Factories.UnitFactory>(Lifetime.Singleton);

            // 3. Buscar e inyectar automáticamente en el BattleManager de la escena
            builder.RegisterComponentInHierarchy<BattleManager>();
        }
    }
}