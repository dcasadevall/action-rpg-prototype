using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Levels.Signals;
using EvokeGames.Game.Signaling;
using EvokeGames.Game.Utils;
using EvokeGames.Math.Random;
using UnityEngine;

namespace EvokeGames.Game.Levels.Implementations {
    public class LevelGenerator : ILevelGenerator {
        private readonly ISignaler _signaler;
        private readonly IRandomProvider _randomProvider;
        private readonly ILevelGrid _levelGrid;
        private readonly ILevelGenerationData _levelGenerationData;
        private Transform _rootTransform;
        private Transform _currentLeaf;

        public LevelGenerator(ISignaler signaler,
                              ILevelGrid levelGrid,
                              ILevelGenerationData levelGenerationData,
                              IRandomProvider randomProvider) {
            _signaler = signaler;
            _randomProvider = randomProvider;
            _levelGrid = levelGrid;
            _levelGenerationData = levelGenerationData;
        }

        public void GenerateLevel(Transform root) {
            _rootTransform = root;
            _currentLeaf = root;
            _signaler.FireSignal(new WillGenerateLevelSignal(root));
            ILevelBlockInstance startingBlock = InstantiateBlockWithoutDoors(_levelGenerationData.StartingBlockPrefab);
            using (var enumerator = GenerateLevelEnumerator(startingBlock).GetEnumerator()) {
                do { } while (enumerator.MoveNext());
            }
            _signaler.FireSignal(new DidGenerateLevelSignal());
        }

        // This is exposed for prototyping (not exposed in interface)
        // We allow the caller to provide us with an already instantiated starting block
        // Also used internally for generating each step
        public IEnumerable<ILevelBlockInstance> GenerateLevelEnumerator(ILevelBlockInstance startingBlock) {
            _rootTransform = _rootTransform != null ? _rootTransform : startingBlock.Transform.parent;
            _currentLeaf = startingBlock.Transform.parent;
            _levelGrid.RegisterBlockInstance(startingBlock);

            LevelGenerationContext levelGenerationContext = new LevelGenerationContext();

            Queue<ILevelBlockInstance> queue = new Queue<ILevelBlockInstance>();
            queue.Enqueue(startingBlock);
            while (queue.Count > 0) {
                ILevelBlockInstance levelBlock = queue.Dequeue();

                // Add a random amount of doors to the block.
                // Iterate through these doors, connecting blocks to them.
                WallElement[] generatedDoors = AddRandomDoorNumber(levelBlock, levelGenerationContext);
                foreach (WallElement door in generatedDoors) {
                    ILevelBlockInstance connectedBlock =
                        InstantiateBlock(levelBlock, door, levelGenerationContext);
                    if (connectedBlock == null) {
                        // Invalid block. Skip this door:
                        levelBlock.BlockDoor(door);
                        yield return null;
                        continue;
                    }

                    connectedBlock.Transform.name += string.Format(" {0}", levelGenerationContext.numBlocksSpawned);
                    levelGenerationContext.numBlocksSpawned++;

                    queue.Enqueue(connectedBlock);
                    yield return connectedBlock;
                }
            }
        }

        public void ClearLevel(Transform root) {
            // Clear InMemory Grid
            _levelGrid.Clear();

            // Clear instantiated blocks
            for (int i = 0; i < root.childCount; i++) {
                if (Application.isPlaying) {
                    Object.Destroy(root.GetChild(i).gameObject);
                } else {
                    Object.DestroyImmediate(root.GetChild(i).gameObject);
                }
            }
        }

        private WallElement[] AddRandomDoorNumber(ILevelBlockInstance levelBlockInstance,
                                                  LevelGenerationContext levelGenerationContext) {
            if (levelGenerationContext.hasSpawnedExit) {
                EvokeDebug.LogFeature(AppLoggedFeature.Level, "Already spawned exit. Will not add more doors.");
                return new WallElement[0];
            }

            List<WallSide> wallSidesWithoutDoors = levelBlockInstance.GetWallSidesWithoutDoors();
            if (wallSidesWithoutDoors.Count == 0) {
                EvokeDebug.LogError(AppLoggedFeature.Level, "Level block does not have any walls without doors.");
                return new WallElement[0];
            }

            int numDoorsToAdd = _randomProvider.GetRandomIntegerInRange(1, wallSidesWithoutDoors.Count + 1);
            WallElement[] addedDoors = new WallElement[numDoorsToAdd];

            // Shuffle the doors to randomize them:
            for (int i = 0; i < wallSidesWithoutDoors.Count - 1; i++) {
                int swappedIndex = _randomProvider.GetRandomIntegerInRange(i, wallSidesWithoutDoors.Count);
                WallSide tmp = wallSidesWithoutDoors[i];
                wallSidesWithoutDoors[i] = wallSidesWithoutDoors[swappedIndex];
                wallSidesWithoutDoors[swappedIndex] = tmp;
            }

            for (int i = 0; i < numDoorsToAdd; i++) {
                WallSide chosenSide = wallSidesWithoutDoors[i];
                int numTiles = chosenSide == WallSide.Left || chosenSide == WallSide.Right
                    ? levelBlockInstance.NumTilesHeight
                    : levelBlockInstance.NumTilesWidth;

                //int chosenTile = this._randomProvider.GetRandomIntegerInRange(0, numTiles);
                // Pick middle door for now
                int chosenTile = 0;
                if (numTiles % 2 == 0) {
                    chosenTile = _randomProvider.GetRandomIntegerInRange(numTiles / 2, numTiles / 2 + 1);
                } else {
                    chosenTile = numTiles / 2;
                }

                WallElement door = levelBlockInstance.MakeDoor(chosenSide, chosenTile, WallElement.Empty);
                addedDoors[i] = door;
            }

            return addedDoors;
        }

        private ILevelBlockInstance InstantiateBlock(ILevelBlockInstance parentBlock,
                                                     WallElement parentDoor,
                                                     LevelGenerationContext context) {
            if (context.numBlocksSpawned >= _levelGenerationData.MinNumberOfBlocksToSpawn) {
                int numBlocks = Mathf.Max(0, _levelGenerationData.MaxNumberOfBlocksToSpawn - context.numBlocksSpawned);
                if (numBlocks == 0 && !context.hasSpawnedExit) {
                    context.hasSpawnedExit = true;
                    return InstantiateExit(parentBlock, parentDoor, _levelGenerationData);
                }

                float chance = 1 / (float) numBlocks;
                float result = _randomProvider.GetRandomFloatInRange(0, 1);
                if (result <= chance && !context.hasSpawnedExit) {
                    context.hasSpawnedExit = true;
                    return InstantiateExit(parentBlock, parentDoor, _levelGenerationData);
                }
            }

            HashSet<IPrefabReference> invalidBlocks = new HashSet<IPrefabReference>();
            IPrefabReference levelBlockData = PickRandomLevelBlockData();

            // TODO: Having to instantiate a block just to get the instance data should not be necessary
            ILevelBlockInstance levelBlockInstance =
                InstantiateLevelBlockConnectingDoor(levelBlockData, parentBlock, parentDoor);
            while (!_levelGrid.RegisterBlockInstance(levelBlockInstance)) {
                EvokeDebug.LogFeature(AppLoggedFeature.Level,
                                      "Regenerating invalid block placement: {0}",
                                      levelBlockInstance.Transform.gameObject.name);
                levelBlockInstance.Destroy();
                invalidBlocks.Add(levelBlockData);
                if (invalidBlocks.Count == _levelGenerationData.LevelBlockPool.Length) {
                    levelBlockInstance = null;
                    break;
                }

                levelBlockData = PickRandomLevelBlockData();
                levelBlockInstance = InstantiateLevelBlockConnectingDoor(levelBlockData, parentBlock, parentDoor);
            }

            return levelBlockInstance;
        }

        private ILevelBlockInstance InstantiateExit(ILevelBlockInstance parentBlock,
                                                    WallElement parentDoor,
                                                    ILevelGenerationData levelGenerationData) {
            ILevelBlockInstance exit =
                InstantiateLevelBlockConnectingDoor(levelGenerationData.ExitPrefab, parentBlock, parentDoor);
            exit.Transform.name = "Exit";

            return exit;
        }

        private IPrefabReference PickRandomLevelBlockData() {
            int randomIndex = _randomProvider.GetRandomIntegerInRange(0, _levelGenerationData.LevelBlockPool.Length);
            return _levelGenerationData.LevelBlockPool[randomIndex];
        }

        private ILevelBlockInstance InstantiateBlockWithoutDoors(IPrefabReference levelBlockPrefab) {
            ILevelBlockInstance levelBlockInstance = new LevelBlockBuilder(_randomProvider, levelBlockPrefab)
                                                     .WithRootTransform(_currentLeaf).Build();

            _signaler.FireSignal(new BlockRegisteredSignal(levelBlockInstance));
            return levelBlockInstance;
        }

        private ILevelBlockInstance InstantiateLevelBlockConnectingDoor(IPrefabReference levelBlockPrefab,
                                                                        ILevelBlockInstance parentBlock,
                                                                        WallElement door) {
            ILevelBlockInstance levelBlockInstance = new LevelBlockBuilder(_randomProvider, levelBlockPrefab)
                                                     .WithRootTransform(_currentLeaf)
                                                     .WithConnectedBlock(parentBlock, door)
                                                     .Build();

            _signaler.FireSignal(new BlockRegisteredSignal(levelBlockInstance));
            return levelBlockInstance;
        }
    }
}