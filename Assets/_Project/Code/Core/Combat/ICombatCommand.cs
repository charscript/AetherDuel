namespace AetherDuel.Core.Combat
{
    public interface ICombatCommand
    {
        /// <summary>
        /// Ejecuta la lógica del comando modificando el estado del combate.
        /// </summary>
        void Execute(CombatState state);

        /// <summary>
        /// Revierte los cambios realizados por Execute.
        /// </summary>
        void Undo();
    }
}