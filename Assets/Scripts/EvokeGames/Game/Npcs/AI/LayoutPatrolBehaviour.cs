using EvokeGames.Debug;
using EvokeGames.Game.Levels.Layout;
using EvokeGames.Game.Levels.Layout.LayoutElements;
using EvokeGames.Game.Pathfinding;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EvokeGames.Game.Npcs.AI {
    // NOTE: We use SerializedMonoBehaviour here so we can serialize an interface.
    // One could just serialize the concrete implementation instead.
    [RequireComponent(typeof(IAstarAI))]
    [InfoBox("Objects with this behaviour will choose the closest patrol route to roam in.")]
    public class LayoutPatrolBehaviour : SerializedMonoBehaviour, ILayoutPatrolHandler, ILayoutElement {
        [SerializeField]
        private IAstarAI _astarAi;
        private IPatrolRoute _patrolRoute;
        private int _index;
        private bool _isPatrolling = false;
        
        public void HandleSpawn(ILayout layout) {
            // Find closest route
            IPatrolRoute closestRoute = null;
            float closestDistance = float.MaxValue;
            foreach (var layoutPatrolRoute in layout.PatrolRoutes) {
                foreach (var patrolNode in layoutPatrolRoute.PatrolNodes) {
                    float distance = Vector3.Distance(transform.position, patrolNode.Transform.position);
                    if (closestRoute == null || distance < closestDistance) {
                        closestDistance = distance;
                        closestRoute = layoutPatrolRoute;
                    }
                }
            }

            if (closestRoute == null) {
                EvokeDebug.LogFeature(AppLoggedFeature.Level, "No patrol routes found in layout. NPC will not roam.");
                return;
            }

            // Assign route and start at closest node.
            _patrolRoute = closestRoute;
        }

        private void Update() {
            if (_patrolRoute == null) {
                return;
            }

            if (!_isPatrolling) {
                return;
            }
            
            bool search = false;
            // Check if the agent has reached the current target.
            // We must check for 'pathPending' because otherwise we might
            // detect that the agent has reached the *previous* target
            // because the new path has not been calculated yet.
            if (_astarAi.reachedDestination && !_astarAi.pathPending) {
                _index = _index + 1;
                search = true;
            }
            // Wrap around to the start of the targets array if we have reached the end of it
            _index = _index % _patrolRoute.NumNodes;
            _astarAi.destination = _patrolRoute.GetNodeAtIndex(_index).Transform.position;
            // Immediately calculate a path to the target.
            // Note that this needs to be done after setting the destination.
            if (search) {
                _astarAi.SearchPath();
            }
        }

        public void StartPatrol() {
            float closestDistance = float.MaxValue;
            int nodeIndex = 0;
            foreach (var node in _patrolRoute.PatrolNodes) {
                float distance = Vector3.Distance(transform.position, node.Transform.position);
                if (distance < closestDistance) {
                    closestDistance = distance;
                    _index = nodeIndex;
                }

                nodeIndex++;
            }

            _isPatrolling = true;
        }

        public void InterruptPatrol() {
            _isPatrolling = false;
        }
    }
}