using UnityEngine;

namespace EvokeGames.Game.Levels.Implementations {
    public class TileRegisteredSignal {
        private readonly Vector2 _center;
        private readonly float _tileWidth;
        private readonly float _tileHeight;

        public TileRegisteredSignal(Vector2 center, float tileWidth, float tileHeight) {
            _center = center;
            _tileWidth = tileWidth;
            _tileHeight = tileHeight;
        }
    }
}