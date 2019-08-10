
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public class LevelGridUpdatedSignal {
        public readonly int width;
        public readonly int height;
        public readonly Vector3 center;
        
        public LevelGridUpdatedSignal(Vector3 center, int width, int height) {
            this.center = center;
            this.width = width;
            this.height = height;
        }
    }
}