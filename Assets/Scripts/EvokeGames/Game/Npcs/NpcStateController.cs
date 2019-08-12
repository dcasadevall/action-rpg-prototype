using EvokeGames.Game.Levels.Layout.LayoutElements;
using EvokeGames.Game.Npcs.AI;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EvokeGames.Game.Npcs {
    public class NpcStateController : SerializedMonoBehaviour {
        [Required]
        [SerializeField]
        private Animator _animator;

        [Required]
        [SerializeField]
        private ILayoutPatrolHandler _layoutPatrolHandler;
        
        [Required]
        [SerializeField]
        private ISightSense _sightSense;

        [Required]
        [SerializeField]
        private IAstarAI _astarAi;

        private void Awake() {
            NpcStateContext context = new NpcStateContext();
            foreach (var npcState in _animator.GetBehaviours<NpcState>()) {
                npcState.LayoutPatrolHandler = _layoutPatrolHandler;
                npcState.SightSense = _sightSense;
                npcState.AstarAi = _astarAi;
                npcState.Context = context;
            }
        }
    }
}