namespace EvokeGames.Game.Levels.Signals {
    public class DoorConnectedSignal {
        public readonly ILevelBlockInstance fromBlock;
        public readonly WallElement fromDoor;
        public readonly ILevelBlockInstance toBlock;

        public DoorConnectedSignal(ILevelBlockInstance fromBlock, WallElement fromDoor, ILevelBlockInstance toBlock) {
            this.fromBlock = fromBlock;
            this.fromDoor = fromDoor;
            this.toBlock = toBlock;
        }
    }
}