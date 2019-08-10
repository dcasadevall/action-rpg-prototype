namespace EvokeGames.Game.Signaling {
    // Useful for testing out classes when dependencies are not installed (i.e: editor)
    public class NoopSignaler : ISignaler {
        public void FireSignal<T>(T data) {
            // Does nothing
        }
    }
}