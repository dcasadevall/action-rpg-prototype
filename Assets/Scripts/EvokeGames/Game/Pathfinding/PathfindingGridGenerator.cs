using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Levels.Signals;
using Pathfinding;

namespace EvokeGames.Game.Pathfinding {
    public class PathfindingGridGenerator {
        public void HandleBlockRegistered(BlockRegisteredSignal signal) {
            GridGraph graph = (GridGraph) AstarPath.active.data.AddGraph(typeof(GridGraph));
            graph.center = signal.levelBlockInstance.Transform.position;
            graph.SetDimensions(signal.levelBlockInstance.NumTilesWidth * signal.levelBlockInstance.TileWidthSize,
                                signal.levelBlockInstance.NumTilesHeight * signal.levelBlockInstance.TileHeightSize,
                                1);
            graph.collision.heightCheck = false;
        }

        public void HandleLevelGenerated(LevelGeneratedSignal signal) {
            AstarPath.active = signal.root.gameObject.AddComponent<AstarPath>();
        }
    }
}