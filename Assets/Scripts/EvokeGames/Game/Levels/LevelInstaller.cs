using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Serialized;
using EvokeGames.Math.Random;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels {
    public class LevelInstaller : MonoInstaller {
        [SerializeField]
        private SerializedLevelGenerationData _levelGenerationData;

        [SerializeField]
        private bool _debugGrid;
        
        public override void InstallBindings() {
            Container.Bind<IRandomProvider>().To<UniformlyDistributedRandomProvider>().AsSingle();
            Container.Bind<ILevelGenerator>().To<LevelGenerator>().AsSingle();
            Container.Bind<ILevelGrid>().To<LevelGrid>().AsSingle();
            Container.Bind<bool>().WithId("DebugGrid").FromInstance(_debugGrid).AsSingle();
            Container.Bind<IInitializable>().To<LevelSpawner>().AsSingle();
            
            // TODO: This will be injected from another context once we have multiple levels.
            Container.Bind<ILevelGenerationData>().To<SerializedLevelGenerationData>()
                     .FromInstance(_levelGenerationData).AsSingle();
        }
    }
}