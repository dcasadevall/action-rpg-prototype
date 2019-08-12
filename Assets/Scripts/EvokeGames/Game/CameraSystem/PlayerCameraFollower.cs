using EvokeGames.Game.Players;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.CameraSystem {
    public class PlayerCameraFollower : ITickable {
        private readonly Camera _camera;
        private IPlayer _player;

        public PlayerCameraFollower(Camera camera) {
            _camera = camera;
        }

        public void HandlePlayerSpawned(PlayerSpawnedSignal playerSpawnedSignal) {
            _player = playerSpawnedSignal.player;
        }

        public void Tick() {
            if (_player == null) {
                return;
            }
            
            _camera.transform.position = new Vector3(_player.Transform.position.x + 3,
                                                     _camera.transform.position.y,
                                                     _player.Transform.position.z - 5);
        }
    }
}