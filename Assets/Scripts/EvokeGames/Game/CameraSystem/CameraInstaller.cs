using EvokeGames.Game.Players;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.CameraSystem {
    public class CameraInstaller : MonoInstaller {
        [SerializeField]
        [Required]
        private GameObject _cameraPrefab;
        
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<PlayerCameraFollower>().AsSingle();
            Container.Bind<Camera>().FromComponentInNewPrefab(_cameraPrefab).AsSingle().NonLazy();
            
            Container.BindSignal<PlayerSpawnedSignal>()
                     .ToMethod<PlayerCameraFollower>(x => x.HandlePlayerSpawned).FromResolve();
        }
    }
}