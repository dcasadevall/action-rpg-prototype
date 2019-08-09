using System.Collections.Generic;
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public interface ILevelGenerator {
        void GenerateLevel();
        void ClearLevel();
        IEnumerable<ILevelBlockInstance> GenerateLevelEnumerator(ILevelBlockInstance startingBlock);
    }
}