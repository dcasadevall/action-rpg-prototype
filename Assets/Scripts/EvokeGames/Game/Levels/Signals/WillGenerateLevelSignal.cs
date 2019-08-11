
using UnityEngine;

namespace EvokeGames.Game.Levels.Signals {
    public class WillGenerateLevelSignal {
        public readonly Transform root;
        
        public WillGenerateLevelSignal(Transform root) {
            this.root = root;
        }
    }
}