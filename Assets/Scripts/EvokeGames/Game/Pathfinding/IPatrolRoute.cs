using System.Collections.Generic;

namespace EvokeGames.Game.Pathfinding {
    public interface IPatrolRoute {
        int NumNodes { get; }
        IEnumerable<IWaypoint> PatrolNodes { get; }
        IWaypoint GetNodeAtIndex(int index);
    }
}