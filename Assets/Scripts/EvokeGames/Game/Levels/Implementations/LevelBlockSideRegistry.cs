using System;
using Castle.Core.Internal;

namespace EvokeGames.Game.Levels.Implementations {
    [Serializable]
    public class LevelBlockSideRegistry {
        public LevelBlockSide[] sides = new LevelBlockSide[4];
        
        public LevelBlockSide this[WallSide side] {
            get {
                return sides[(int) side - 1];
            }
            set {
                sides[(int) side - 1] = value;
            }
        }

        public bool ContainsKey(WallSide wallTileSide) {
            return this[wallTileSide] != null;
        }
    }
}