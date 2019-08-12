using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Pathfinding;
using EvokeGames.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EvokeGames.Game.Levels.Layout {
    public class LayoutBehaviour : MonoBehaviour, ILayout {
        [SerializeField]
        [HideInInspector]
        private bool _isBaked;
        
        [SerializeField]
        private PatrolRoute[] _patrolRoutes = {};
        public IEnumerable<IPatrolRoute> PatrolRoutes {
            get {
                if (_patrolRoutes == null) {
                    EvokeDebug.LogError(AppLoggedFeature.Level, "Patrol Nodes not baked for layout: {0}. This may affect performance.", name);
                    BakePatrolNodes();
                }
                return _patrolRoutes;
            }
        }

        private void Awake() {
            if (!_isBaked) {
                EvokeDebug.LogError(AppLoggedFeature.Level, "Patrol Nodes not baked for layout: {0}. This may affect performance.", name);
                BakePatrolNodes();
            }
        }

        [Button("Bake Patrol Nodes", ButtonSizes.Medium)]
        [DisableInPlayMode]
        public void BakePatrolNodes() {
            _isBaked = true;
            Dictionary<WaypointType, PatrolRoute> routeMap = new Dictionary<WaypointType, PatrolRoute>();
            foreach (var waypoint in GetComponentsInChildren<Waypoint>()) {
                if (!routeMap.ContainsKey(waypoint.WaypointType)) {
                    routeMap[waypoint.WaypointType] = new PatrolRoute(waypoint);
                } else {
                    routeMap[waypoint.WaypointType].AddNode(waypoint);
                }
            }

            _patrolRoutes = routeMap.Values.ToArray();
        }
    }
}