using System.Collections.Generic;
using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Serialized;
using EvokeGames.Math.Random;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels.Prototype {
    /// <summary>
    /// A Prototype behaviour useful for testing level generation.
    /// It uses a serialized starting block instead of the one injected by context.
    /// This allows for a block in the scene being used as a starting point.
    /// </summary>
    [ExecuteInEditMode]
    public class LevelGeneratingBehaviour : MonoBehaviour {
        [SerializeField]
        private bool _debugGrid;

        [SerializeField]
        [Required]
        private LevelBlockBehaviour _startingBlock;

        [SerializeField]
        [Required]
        private SerializedLevelGenerationData _levelGenerationData;

        private IEnumerator<ILevelBlockInstance> _enumerator;
        private ILevelGenerator _levelGenerator;

        private void Awake() {
            // TODO: Figure out how to inject this so it is usable in editor.
            _levelGenerator = new LevelGenerator(new LevelGrid(_debugGrid),
                                                 _levelGenerationData,
                                                 new UniformlyDistributedRandomProvider());
        }

        private void Start() {
            using (var enumerator = _levelGenerator.GenerateLevelEnumerator(_startingBlock).GetEnumerator()) {
                do { } while (enumerator.MoveNext());
            }
        }

        [ButtonGroup("Level Generation")]
        [Button("Generate Step", ButtonSizes.Medium)]
        private void GenerateStep() {
            if (_enumerator == null) {
                _enumerator = _levelGenerator
                              .GenerateLevelEnumerator(_startingBlock.GetComponent<ILevelBlockInstance>())
                              .GetEnumerator();
            }

            _enumerator.MoveNext();
        }

        [ButtonGroup("Level Generation")]
        [Button("Generate Level", ButtonSizes.Medium)]
        private void GenerateLevel() {
            ClearLevel();
            _levelGenerator.GenerateLevel();
            _enumerator = null;
        }

        [ButtonGroup("Level Generation")]
        [Button("Clear Level", ButtonSizes.Medium)]
        private void ClearLevel() {
            _levelGenerator.ClearLevel();

            for (int i = _startingBlock.transform.parent.childCount - 1; i >= 0; i--) {
                Transform block = _startingBlock.transform.parent.GetChild(i);
                if (block == _startingBlock.transform) {
                    continue;
                }

                DestroyImmediate(block.gameObject);
            }

            GameObject startingBlockObject = _startingBlock.gameObject;
            _startingBlock.GetComponent<LevelBlockGeneratingBehaviour>().Generate();

            // We need to do this because "Generate" destroys / adds behaviour.
            _startingBlock = startingBlockObject.GetComponent<LevelBlockBehaviour>();
            _enumerator = null;
        }
    }
}