using UnityEngine;

namespace EvokeGames.Game.Levels.Layout {
    public class LayoutSpawner : MonoBehaviour, ILayoutSpawner {
        [SerializeField]
		[Tooltip("The list of prefabs that can be spawned as layout for this room.")]
        private GameObject[] _layoutPool;

        public void SpawnLayout(Transform parent) {
            if (_layoutPool.Length == 0) {
                return;
            }

            GameObject selectedLayout = _layoutPool[Random.Range(0, _layoutPool.Length)];
            GameObject spawnedLayout = Instantiate(selectedLayout);
            spawnedLayout.transform.parent = parent;
            
            foreach (var layoutElementSpawner in spawnedLayout.GetComponentsInChildren<LayoutElementSpawner>()) {
                layoutElementSpawner.Spawn();
            }
        }
    }
}