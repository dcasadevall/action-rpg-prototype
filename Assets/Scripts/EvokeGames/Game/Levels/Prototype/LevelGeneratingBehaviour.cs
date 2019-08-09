using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Game.Levels.Serialized;
using EvokeGames.Math.Random;
using Sirenix.OdinInspector;
using UnityEditor.Experimental.SceneManagement;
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
        private SerializedLevelGenerationData _levelGenerationData;

        private ILevelBlockInstance _startingBlock;
        private IEnumerator<ILevelBlockInstance> _enumerator;
        private IRandomProvider randomProvider = new UniformlyDistributedRandomProvider();

        // TODO: We should be able to do this with D.I.
        // The problem right now is there are methods called in-editor.
        private LevelGenerator _levelGenerator;

        private LevelGenerator LevelGenerator {
            get {
                if (_levelGenerator == null) {
                    _levelGenerator = new LevelGenerator(new LevelGrid(_debugGrid),
                                                         _levelGenerationData,
                                                         randomProvider);
                }

                return _levelGenerator;
            }
        }

        // When starting the game, spawn the level.
        private void Start() {
            if (!Application.isPlaying) {
                return;
            }

            GenerateLevel();
        }

        // In Editor only, we generate the starting block if it does not yet exist.
        private void Update() {
            if (Application.isPlaying) {
                return;
            }

            // Don't create test block if in prefab editor mode.
            if (PrefabStageUtility.GetCurrentPrefabStage() != null) {
                return;
            }

            if (transform.childCount == 0) {
                EvokeDebug.LogFeature(LoggedFeature.Editor, "Generating Starting block");
                _startingBlock = new LevelBlockBuilder(randomProvider,
                                                       _levelGenerationData.StartingBlockPrefab)
                                 .WithRootTransform(transform).Build();
            }
        }

        [ButtonGroup("Level Generation")]
        [Button("Generate Step", ButtonSizes.Medium)]
        [DisableInPlayMode]
        private void GenerateStep() {
            if (_enumerator == null) {
                _enumerator = LevelGenerator
                              .GenerateLevelEnumerator(_startingBlock)
                              .GetEnumerator();
            }

            _enumerator.MoveNext();
        }

        [ButtonGroup("Level Generation")]
        [Button("Generate Level", ButtonSizes.Medium)]
        [DisableInPlayMode]
        private void GenerateLevel() {
            ClearLevel();
            LevelGenerator.GenerateLevel(transform);
            _enumerator = null;
        }

        [ButtonGroup("Level Generation")]
        [Button("Clear Level", ButtonSizes.Medium)]
        [DisableInPlayMode]
        private void ClearLevel() {
            LevelGenerator.ClearLevel(transform);
            _enumerator = null;
        }
    }
}