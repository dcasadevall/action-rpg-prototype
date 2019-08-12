using System;
using UnityEngine;

namespace EvokeGames.Game.Levels.Layout.LayoutElements {
    [Serializable]
    public class LayoutElementPoolEntry {
        public LayoutElementType elementType;
        public GameObject[] prefabPool;
    }
}