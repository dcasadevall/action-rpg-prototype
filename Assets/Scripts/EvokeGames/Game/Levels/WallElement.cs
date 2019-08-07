
using System;
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public enum WallElementType {
        Invalid,
        Door,
        Tile
    }
    
    [Serializable]
    public class WallElement {
        // These need to be public for serialization to work.
        // Consider interfacing it out?
        public WallElementType type;
        public Transform transform;
        public WallSide side;
        
        /// <summary>
        /// Always from bottom to top or left to right.
        /// Depending on the side, this has a different meaning.
        /// i.e:
        /// left side, index 2 means we are at x = 2, y = 0
        /// top side, index 2 means we are at x = height - 1, y = 2
        /// </summary>
        public int tileIndex;
        
        public WallElement(int tileIndex, WallSide side, WallElementType type, Transform transform) {
            this.tileIndex = tileIndex;
            this.side = side;
            this.type = type;
            this.transform = transform;
        }

        public static WallElement Empty {
            get {
                return new WallElement(-1, WallSide.Invalid, WallElementType.Invalid, transform: null);
            }
        }
    }
}