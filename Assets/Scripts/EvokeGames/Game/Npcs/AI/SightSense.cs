using System;
using System.Collections.Generic;
using EvokeGames.Util;
using UnityEngine;

namespace EvokeGames.Game.Npcs.AI {
    public interface ISightSense {
        event EventHandler<SenseEventArgs> CharactersSighted;
        event EventHandler<SenseEventArgs> CharactersNoLongerSighted;
        
        /// <summary>
        /// Characters that were confirmed to be found. I.e: Direct sight.
        /// </summary>
        IEnumerable<Transform> SightedCharacters { get; }
    }
}