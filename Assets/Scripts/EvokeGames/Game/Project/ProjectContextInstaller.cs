using EvokeGames.Game.Signaling;
using EvokeGames.Math.Random;
using Zenject;

namespace EvokeGames.Game.Project {
    public class ProjectContextInstaller : MonoInstaller {
        public override void InstallBindings() {
            SignalBusInstaller.Install(Container);
            Container.Bind<IRandomProvider>().To<UniformlyDistributedRandomProvider>().AsSingle();
            Container.Bind<ISignaler>().To<ZenjectSignaler>().AsSingle();
        }
    }
}