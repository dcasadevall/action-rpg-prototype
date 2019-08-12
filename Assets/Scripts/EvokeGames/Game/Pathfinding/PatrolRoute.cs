using System;
using System.Collections.Generic;
using UnityEngine;

namespace EvokeGames.Game.Pathfinding {
    [Serializable]
    public class PatrolRoute : IPatrolRoute {
        /// <summary>
        /// The type of waypoints in this route. A route will only ever contain
        /// waypoints of the same type.
        /// If null, no waypoints have been added to this route yet.
        /// </summary>
        public WaypointType WaypointType { get; }

        [SerializeField]
        private List<Waypoint> _patrolNodes = new List<Waypoint>();

        public IEnumerable<IWaypoint> PatrolNodes {
            get {
                return _patrolNodes;
            }
        }

        public int NumNodes {
            get {
                return _patrolNodes.Count;
            }
        }

        public PatrolRoute(Waypoint startingNode) {
            WaypointType = startingNode.WaypointType;
            _patrolNodes.Add(startingNode);
        }

        public IWaypoint GetNodeAtIndex(int index) {
            return _patrolNodes[index];
        }

        public void AddNode(Waypoint node) {
            if (node.WaypointType != WaypointType) {
                throw new
                    ArgumentException($"Adding node of different type than the route's node. Expected: {WaypointType}. Got: {node.WaypointType}");
            }

            _patrolNodes.Add(node);
        }
    }
}