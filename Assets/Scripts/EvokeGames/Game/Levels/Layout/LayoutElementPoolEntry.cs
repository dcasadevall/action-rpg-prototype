using System;
using EvokeGames.Game.Levels.Layout;
using UnityEngine;

namespace DefaultNamespace {
    [Serializable]
    public class LayoutElementPoolEntry {
        public LayoutElementType elementType;
        public GameObject[] prefabPool;
    }
}