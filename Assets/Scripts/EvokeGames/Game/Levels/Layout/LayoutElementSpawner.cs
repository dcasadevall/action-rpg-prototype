using EvokeGames.Math;
using UnityEngine;

namespace EvokeGames.Game.Levels.Layout {
    public class LayoutElementSpawner : MonoBehaviour {
        [SerializeField]
        private LayoutElementType _elementType;
        
        [SerializeField]
        [Range(0, 100)]
        private float _spawnChance = 100;

        [SerializeField]
        private LayoutElementPoolData _poolData;

        public void Spawn() {
            if (Random.Range(0, _spawnChance) >= _spawnChance) {
                return;
            }

            foreach (var layoutElementPool in _poolData.layoutElementPools) {
                if (layoutElementPool.elementType == _elementType) {
                    var instantiatedElement =
                        Instantiate(layoutElementPool.prefabPool[Random.Range(0, layoutElementPool.prefabPool.Length)]);

                    instantiatedElement.transform.SetParent(transform, worldPositionStays: false);
                    break;
                }
            }
        }
    }
}