using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Levels;
using EvokeGames.Game.Levels.Signals;
using Pathfinding;
using Sirenix.Utilities;

namespace EvokeGames.Game.Pathfinding {
    public class PathfindingGridGenerator {
        Dictionary<ILevelBlockInstance, GridGraph> _graphMap = new Dictionary<ILevelBlockInstance, GridGraph>();
        private Queue<DoorConnectedSignal> _doorConnectedSignals = new Queue<DoorConnectedSignal>();
        
        public void HandleBlockRegistered(BlockRegisteredSignal signal) {
            GridGraph graph = (GridGraph) AstarPath.active.data.AddGraph(typeof(GridGraph));
            graph.center = signal.levelBlockInstance.Transform.position;
            graph.SetDimensions(signal.levelBlockInstance.NumTilesWidth * signal.levelBlockInstance.TileWidthSize,
                                signal.levelBlockInstance.NumTilesHeight * signal.levelBlockInstance.TileHeightSize,
                                1);
            graph.collision.heightCheck = false;
            _graphMap[signal.levelBlockInstance] = graph;
        }

        public void HandleWillGenerateLevel(WillGenerateLevelSignal signal) {
            AstarPath.active = signal.root.gameObject.AddComponent<AstarPath>();
            AstarPath.active.logPathResults = PathLog.OnlyErrors; // TODO: Settings injected
            AstarPath.active.scanOnStartup = false;
        }

        public void HandleDidGenerateLevel(DidGenerateLevelSignal signal) {
            AstarPath.active.Scan();
            _doorConnectedSignals.ForEach(AddGridConnection);
            _doorConnectedSignals.Clear();
        }

        public void HandleDoorConnected(DoorConnectedSignal signal) {
            // We can't immediately add the link. We have to wait until the grid is scanned, after the whole level is generated.
            _doorConnectedSignals.Enqueue(signal);
        }

        private void AddGridConnection(DoorConnectedSignal signal) {
            GridGraph fromGraph = _graphMap[signal.fromBlock];
            GridGraph toGraph = _graphMap[signal.toBlock];
            
            AstarPath.active.AddWorkItem(new AstarWorkItem(ctx => {
                var fromConnectingNode = fromGraph.GetNearest(signal.fromDoor.transform.position).node;
                var toConnectingNode = toGraph.GetNearest(signal.toBlock.FirstConnectedDoor.transform.position).node;
                fromConnectingNode.AddConnection(toConnectingNode, (uint)(fromConnectingNode.position - toConnectingNode.position).costMagnitude);
                toConnectingNode.AddConnection(fromConnectingNode, (uint)(toConnectingNode.position - fromConnectingNode.position).costMagnitude);
                
                ctx.QueueFloodFill();
            }));
        }
    }
}