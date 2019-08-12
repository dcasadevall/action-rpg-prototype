using System;
using System.Collections.Generic;
using UnityEngine;

namespace EvokeGames.Game.Npcs.AI {
    public class SenseEventArgs : EventArgs {
        public readonly IEnumerable<Transform> sensedTransforms;
        
        public SenseEventArgs(IEnumerable<Transform> sensedTransforms) {
            this.sensedTransforms = sensedTransforms;
        }
    }
}