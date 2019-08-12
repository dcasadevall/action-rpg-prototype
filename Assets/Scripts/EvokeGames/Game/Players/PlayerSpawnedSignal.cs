namespace EvokeGames.Game.Players {
    public class PlayerSpawnedSignal {
        public readonly IPlayer player;
        
        public PlayerSpawnedSignal(IPlayer player) {
            this.player = player;
        }
    }
}