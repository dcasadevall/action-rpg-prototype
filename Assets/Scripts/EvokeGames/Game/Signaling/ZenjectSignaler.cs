using Zenject;

namespace EvokeGames.Game.Signaling {
    /// <summary>
    /// Implementation of <see cref="ISignaler"/> that uses Zenject's <see cref="SignalBus"/>.
    /// </summary>
    public class ZenjectSignaler : ISignaler {
        private readonly SignalBus _signalBus;

        public ZenjectSignaler(SignalBus signalBus) {
            _signalBus = signalBus;
        }
        
        public void FireSignal<T>(T data) {
            _signalBus.Fire(data);
        }
    }
}