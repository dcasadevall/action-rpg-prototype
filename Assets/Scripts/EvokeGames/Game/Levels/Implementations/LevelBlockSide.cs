using System;

namespace EvokeGames.Game.Levels.Implementations {
    [Serializable]
    public class LevelBlockSide {
        public WallSide side;
        public WallElement[] wallElements;

        public LevelBlockSide(int size, WallSide side) {
            wallElements = new WallElement[size];
            this.side = side;
        }
    }
}