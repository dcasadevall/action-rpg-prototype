namespace EvokeGames.Game.Signaling {
    /// <summary>
    /// Implementors will be used to fire signals, similar to events but with typed event data.
    /// </summary>
    public interface ISignaler {
        void FireSignal<T>(T data);
    }
}