using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Serialized;
using EvokeGames.Game.Levels.Signals;
using EvokeGames.Game.Signaling;
using EvokeGames.Math.Random;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels {
    public class LevelInstaller : MonoInstaller {
        [SerializeField]
        private SerializedLevelGenerationData _levelGenerationData;

        public override void InstallBindings() {
            // Signals
            Container.DeclareSignal<BlockRegisteredSignal>().OptionalSubscriber();
            Container.DeclareSignal<DoorConnectedSignal>().OptionalSubscriber();
            Container.DeclareSignal<TileRegisteredSignal>().OptionalSubscriber();
            Container.DeclareSignal<WillGenerateLevelSignal>().OptionalSubscriber();
            Container.DeclareSignal<DidGenerateLevelSignal>().OptionalSubscriber();
            
            Container.Bind<ISignaler>().To<ZenjectSignaler>().AsSingle();
            Container.Bind<ILevelGenerator>().To<LevelGenerator>().AsSingle();
            Container.Bind<ILevelGrid>().To<LevelGrid>().AsSingle();
            Container.Bind<IInitializable>().To<LevelSpawner>().AsSingle();
            
            // TODO: This will be injected from another context once we have multiple levels.
            Container.Bind<ILevelGenerationData>().To<SerializedLevelGenerationData>()
                     .FromInstance(_levelGenerationData).AsSingle();
        }
    }
}