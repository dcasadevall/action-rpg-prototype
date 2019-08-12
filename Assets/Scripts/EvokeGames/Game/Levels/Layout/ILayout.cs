
using System.Collections.Generic;
using EvokeGames.Game.Pathfinding;

namespace EvokeGames.Game.Levels.Layout {
    public interface ILayout {
        IEnumerable<IPatrolRoute> PatrolRoutes { get; }
    }
}