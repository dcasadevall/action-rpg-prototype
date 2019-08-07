using System.Collections.Generic;
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public interface ILevelGenerator {
        IEnumerable<ILevelBlockInstance> GenerateLevelEnumerator(ILevelBlockInstance startingBlock, ILevelGenerationData levelGenerationData);
        void ClearLevel();
    }

    public static class LevelGeneratorExtensions {
        public static void GenerateLevel(this ILevelGenerator levelGenerator, 
                                         ILevelBlockInstance startingBlock,
                                         ILevelGenerationData levelGenerationData) {
            using (var enumerator = levelGenerator.GenerateLevelEnumerator(startingBlock, levelGenerationData).GetEnumerator()) {
                do { } while (enumerator.MoveNext());
            }
        }
    }
}