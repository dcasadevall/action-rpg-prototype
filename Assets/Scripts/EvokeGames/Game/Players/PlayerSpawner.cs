using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Players {
    public class PlayerSpawner : IInitializable {
        private readonly PlayerBehaviour.Factory _playerFactory;

        public PlayerSpawner(PlayerBehaviour.Factory playerFactory) {
            _playerFactory = playerFactory;
        }
        
        public void Initialize() {
            _playerFactory.Create();
        }
    }
}