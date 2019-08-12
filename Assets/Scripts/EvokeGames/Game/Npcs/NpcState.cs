using EvokeGames.Game.Levels.Layout.LayoutElements;
using EvokeGames.Game.Npcs.AI;
using Pathfinding;
using UnityEngine;

namespace EvokeGames.Game.Npcs {
    public class NpcState : StateMachineBehaviour {
        public ILayoutPatrolHandler LayoutPatrolHandler { get; set; }
        public ISightSense SightSense { get; set; }
        public IAstarAI AstarAi { get; set; }
        public NpcStateContext Context { get; set; }
    }
}
