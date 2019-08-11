using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Signals;
using Zenject;

namespace EvokeGames.Game.Pathfinding {
    public class PathfindingInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.Bind<PathfindingGridGenerator>().AsSingle();
            Container.BindSignal<BlockRegisteredSignal>()
                     .ToMethod<PathfindingGridGenerator>(x => x.HandleBlockRegistered).FromResolve();
            
            Container.BindSignal<LevelGeneratedSignal>()
                     .ToMethod<PathfindingGridGenerator>(x => x.HandleLevelGenerated).FromResolve();
        }
    }
}