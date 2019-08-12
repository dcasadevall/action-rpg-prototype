using EvokeGames.Game.Signaling;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Players {
    public class PlayerBehaviour : MonoBehaviour, IPlayer {
        private readonly ISignaler _signaler;

        public class Factory : PlaceholderFactory<IPlayer> {
        }

        public Transform Transform {
            get {
                return transform;
            }
        }

        [Inject]
        public void Construct(ISignaler signaler) {
            signaler.FireSignal(new PlayerSpawnedSignal(this));
        }
    }
}