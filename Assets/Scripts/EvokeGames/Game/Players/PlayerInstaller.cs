using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Players {
    public class PlayerInstaller : MonoInstaller {
        [SerializeField]
        private GameObject _playerPrefab;

        public override void InstallBindings() {
            Container.DeclareSignal<PlayerSpawnedSignal>();
            
            Container.Bind<IInitializable>().To<PlayerSpawner>().AsSingle();
            Container.BindFactory<IPlayer, PlayerBehaviour.Factory>().FromComponentInNewPrefab(_playerPrefab)
                     .UnderTransformGroup("Players");
        }
    }
}