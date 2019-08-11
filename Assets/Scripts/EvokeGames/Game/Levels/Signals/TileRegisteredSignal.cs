using UnityEngine;

namespace EvokeGames.Game.Levels.Signals {
    public class TileRegisteredSignal {
        // For now, it's okay to pass around this interface, but we should better encapsulate it.
        public readonly ILevelBlockInstance levelBlockInstance;
        public readonly Vector2 center;
        public readonly float tileWidth;
        public readonly float tileHeight;

        public TileRegisteredSignal(ILevelBlockInstance levelBlockInstance, Vector2 center, float tileWidth,
                                    float tileHeight) {
            this.levelBlockInstance = levelBlockInstance;
            this.center = center;
            this.tileWidth = tileWidth;
            this.tileHeight = tileHeight;
        }
    }
}