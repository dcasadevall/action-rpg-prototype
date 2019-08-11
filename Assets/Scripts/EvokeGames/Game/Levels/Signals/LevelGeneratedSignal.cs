
using UnityEngine;

namespace EvokeGames.Game.Levels.Signals {
    public class LevelGeneratedSignal {
        public readonly Transform root;
        
        public LevelGeneratedSignal(Transform root) {
            this.root = root;
        }
    }
}