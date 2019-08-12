using EvokeGames.Debug;
using EvokeGames.Game.Levels.Layout.LayoutElements;
using UnityEngine;

namespace EvokeGames.Game.Levels.Layout {
    public class LayoutSpawner : MonoBehaviour, ILayoutSpawner {
        [SerializeField]
        [Tooltip("The list of prefabs that can be spawned as layout for this room.")]
        private GameObject[] _layoutPool;

        public void SpawnLayout(ILevelBlockInstance levelBlockInstance) {
            if (_layoutPool.Length == 0) {
                return;
            }

            GameObject selectedLayout = _layoutPool[Random.Range(0, _layoutPool.Length)];
            GameObject spawnedLayout = Instantiate(selectedLayout);
            ILayout layout = spawnedLayout.GetComponent<ILayout>();
            if (layout == null) {
                EvokeDebug.LogError(AppLoggedFeature.Level,
                                    "Layout not set for block: {0}. This can lead to perf problems.",
                                    levelBlockInstance);
                layout = spawnedLayout.AddComponent<LayoutBehaviour>();
            }

            spawnedLayout.transform.parent = levelBlockInstance.Transform;

            foreach (var layoutElementSpawner in spawnedLayout.GetComponentsInChildren<LayoutElementSpawner>()) {
                layoutElementSpawner.Spawn(layout);
            }
        }
    }
}