using EvokeGames.Game.Signaling;
using EvokeGames.Math.Random;
using Zenject;

namespace EvokeGames.Game.Project {
    public class ProjectContextInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.Bind<IRandomProvider>().To<UniformlyDistributedRandomProvider>();
            Container.Bind<ISignaler>().To<ZenjectSignaler>().AsSingle();
        }
    }
}