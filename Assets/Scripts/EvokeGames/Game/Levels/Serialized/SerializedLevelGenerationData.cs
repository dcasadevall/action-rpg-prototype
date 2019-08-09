using EvokeGames.Game.Utils;
using UnityEngine;

namespace EvokeGames.Game.Levels.Serialized {
    public class SerializedLevelGenerationData : ScriptableObject, ILevelGenerationData {
        public int minNumberOfBlocksToSpawn;
        public int MinNumberOfBlocksToSpawn {
            get {
                return minNumberOfBlocksToSpawn;
            }
        }
        
        public int maxNumberOfBlocksToSpawn;
        public int MaxNumberOfBlocksToSpawn {
            get {
                return maxNumberOfBlocksToSpawn;
            }
        }

        public GameObject[] levelBlockPool;
        public IPrefabReference[] LevelBlockPool {
            get {
                IPrefabReference[] pool = new IPrefabReference[levelBlockPool.Length];
                for (int i = 0; i < levelBlockPool.Length; i++) {
                    pool[i] = new GameObjectPrefabReference(levelBlockPool[i]);
                }

                return pool;
            }
        }

        public GameObject startPrefab;
        public IPrefabReference StartingBlockPrefab {
            get {
                return new GameObjectPrefabReference(startPrefab);
            }
        }

        public GameObject exitPrefab;
        public IPrefabReference ExitPrefab {
            get {
                return new GameObjectPrefabReference(exitPrefab);
            }
        }
    }
}