using UnityEngine;

namespace EvokeGames.Game.Utils {
    /// <summary>
    /// A prefab reference that uses the game object directly.
    /// </summary>
    public class GameObjectPrefabReference : IPrefabReference {
        private GameObject _prefab;
        public GameObjectPrefabReference(GameObject prefab) {
            this._prefab = prefab;
        }
        
        public GameObject Instantiate() {
            return Object.Instantiate(this._prefab);
        }
    }
}