using UnityEngine;

namespace EvokeGames.Game.Pathfinding {
    public class Waypoint : MonoBehaviour, IWaypoint {
        [SerializeField]
        private WaypointType _waypointType;
        public WaypointType WaypointType {
            get {
                return _waypointType;
            }
        }

        public Transform Transform {
            get {
                return transform;
            }
        }
    }
}
