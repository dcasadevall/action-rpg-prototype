using UnityEngine;

namespace EvokeGames.Game.Pathfinding {
    public interface IWaypoint {
        WaypointType WaypointType { get; }
        Transform Transform { get; }
    }
}