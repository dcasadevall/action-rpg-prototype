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
        
        /// <summary>
        /// Pool used to pick blocks in this level.
        /// </summary>
        IPrefabReference[] LevelBlockPool { get; }
        /// <summary>
        /// Prefab used as a starting block. It must contain a <see cref="ILevelBlockInstance"/> component.
        /// </summary>
        IPrefabReference StartingBlockPrefab { get; }
        /// <summary>
        /// Prefab used as an exit block. It must contain a <see cref="ILevelBlockInstance"/> component.
        /// </summary>
        IPrefabReference ExitPrefab { get; }
    }
}