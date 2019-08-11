namespace EvokeGames.Game.Levels.Signals {
    public class BlockRegisteredSignal {
        public readonly ILevelBlockInstance levelBlockInstance;
        
        public BlockRegisteredSignal(ILevelBlockInstance levelBlockInstance) {
            this.levelBlockInstance = levelBlockInstance;
        }
    }
}