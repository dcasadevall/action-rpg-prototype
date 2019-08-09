using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels {
    public class LevelSpawner : IInitializable {
        private readonly ILevelGenerator _levelGenerator;

        public LevelSpawner(ILevelGenerator levelGenerator) {
            _levelGenerator = levelGenerator;
        }
        
        public void Initialize() {
            _levelGenerator.GenerateLevel(new GameObject("Level").transform);
        }
    }
}