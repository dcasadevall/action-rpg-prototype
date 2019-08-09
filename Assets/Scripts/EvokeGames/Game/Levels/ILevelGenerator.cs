
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public interface ILevelGenerator {
        void GenerateLevel(Transform root);
        void ClearLevel(Transform root);
    }
}