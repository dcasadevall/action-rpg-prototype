using EvokeGames.Game.Utils;

namespace EvokeGames.Game.Levels {
    public interface ILevelGenerationData {
        /// <summary>
        /// The number of blocks to spawn before an exit can be spawned
        /// </summary>
        int MinNumberOfBlocksToSpawn { get; }
        
        /// <summary>
        /// After the MinNumberOfBlocksToSpawn have been spawned, this number will be the max amount
        /// spawned before an exit pops.
        /// </summary>
        int MaxNumberOfBlocksToSpawn { get; }
        
        IPrefabReference[] LevelBlockPool { get; }
        IPrefabReference ExitPrefab { get; }
    }
}