using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Signals;
using Zenject;

namespace EvokeGames.Game.Pathfinding {
    public class PathfindingInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.Bind<PathfindingGridGenerator>().AsSingle();
            Container.BindSignal<BlockRegisteredSignal>()
                     .ToMethod<PathfindingGridGenerator>(x => x.HandleBlockRegistered).FromResolve();
            
            Container.BindSignal<DoorConnectedSignal>()
                     .ToMethod<PathfindingGridGenerator>(x => x.HandleDoorConnected).FromResolve();
            
            Container.BindSignal<WillGenerateLevelSignal>()
                     .ToMethod<PathfindingGridGenerator>(x => x.HandleWillGenerateLevel).FromResolve();
            
            Container.BindSignal<DidGenerateLevelSignal>()
                     .ToMethod<PathfindingGridGenerator>(x => x.HandleDidGenerateLevel).FromResolve();
        }
    }
}