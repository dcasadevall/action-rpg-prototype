using System.Collections.Generic;
using DefaultNamespace;
using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Serialized;
using EvokeGames.Math.Random;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EvokeGames.Game.Levels.Prototype {
    public class LevelGeneratingBehaviour : MonoBehaviour {
        [SerializeField] 
        [OnValueChanged("OnDebugGridChanged")]
        private bool _debugGrid;
        
        [SerializeField]
        private SerializedLevelGenerationData _levelGenerationData;

        [SerializeField]
        [Required]
        private LevelBlockBehaviour _startingBlock;
        
        private IEnumerator<ILevelBlockInstance> _enumerator;

        private ILevelGenerator _levelGenerator;
        private ILevelGenerator LevelGenerator {
            get {
                if (_levelGenerator == null) {
                    _levelGenerator = new LevelGenerator(new LevelGrid(_debugGrid), new UniformlyDistributedRandomProvider());
                }

                return _levelGenerator;
            }
        }

        private void Start() {
            LevelGenerator.GenerateLevel(_startingBlock.GetComponent<ILevelBlockInstance>(), _levelGenerationData);
        }

        private void OnDebugGridChanged() {
            _levelGenerator = null;
        }

        [ButtonGroup("Level Generation")]
        [Button("Generate Step", ButtonSizes.Medium)]
        private void GenerateStep() {
            if (_enumerator == null) {
                _enumerator = LevelGenerator.GenerateLevelEnumerator(_startingBlock.GetComponent<ILevelBlockInstance>(),
                    _levelGenerationData)
                    .GetEnumerator();
            }

            _enumerator.MoveNext();
        }
        
        [ButtonGroup("Level Generation")]
        [Button("Generate Level", ButtonSizes.Medium)]
        private void GenerateLevel() {
            ClearLevel();
            LevelGenerator.GenerateLevel(_startingBlock.GetComponent<ILevelBlockInstance>(), _levelGenerationData);
            _enumerator = null;
        }

        [ButtonGroup("Level Generation")]
        [Button("Clear Level", ButtonSizes.Medium)]
        private void ClearLevel() {
            LevelGenerator.ClearLevel();
            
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