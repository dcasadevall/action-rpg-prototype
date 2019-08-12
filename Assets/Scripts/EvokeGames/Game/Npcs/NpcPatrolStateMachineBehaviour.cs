
using EvokeGames.Game.Npcs.AI;
using EvokeGames.Linq;
using UnityEngine;

namespace EvokeGames.Game.Npcs {
    public class NpcPatrolStateMachineBehaviour : NpcState {
        private Animator _animator;
        
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
            _animator = animator;
            LayoutPatrolHandler.StartPatrol();
            SightSense.CharactersSighted += HandleCharactersSighted;
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
            SightSense.CharactersSighted -= HandleCharactersSighted;
        }

        private void HandleCharactersSighted(object sender, SenseEventArgs args) {
            if (args.sensedTransforms.Count() == 0) {
                return;
            }
            
            // For now, just chaste the first character
            Context.engagedCharacter = args.sensedTransforms.First();
            LayoutPatrolHandler.InterruptPatrol();
            _animator.SetTrigger("EngagedCharacter");
        }
    }
}
