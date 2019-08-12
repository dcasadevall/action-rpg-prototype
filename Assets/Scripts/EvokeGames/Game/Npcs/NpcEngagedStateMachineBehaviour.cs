
using UnityEngine;

namespace EvokeGames.Game.Npcs {
    public class NpcEngagedStateMachineBehaviour : NpcState {
        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
            if (AstarAi.reachedDestination && !AstarAi.pathPending) {
                return;
            }
            
            AstarAi.destination = Context.engagedCharacter.position;
            // AstarAi.SearchPath();
        }
    }
}
