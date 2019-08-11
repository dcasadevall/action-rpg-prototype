using System;
using System.Collections.Generic;
using EvokeGames.Math;
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public interface ILevelBlockInstance {
        Transform Transform { get; }
        int NumTilesWidth { get; }
        int NumTilesHeight { get; }
        int TileWidthSize { get; }
        int TileHeightSize { get; }
        
        int NumDoors { get; }
        WallElement FirstConnectedDoor { get; }
        IEnumerable<WallElement> Doors { get; }
        
        TransformData TransformDataForWallElement(WallSide side, int tileIndex);
        WallElement MakeDoor(WallSide side, int tileIndex, WallElement doorFromOtherBlock);
        void BlockDoor(WallElement door);
        
        // TODO: Use factory methods with zenject
        void HandleSpawn();
        void Destroy();
    }

    public static class LevelBlockInstanceExtensions {
        public static List<WallSide> GetWallSidesWithoutDoors(this ILevelBlockInstance levelBlockInstance) {
            HashSet<WallSide> wallSidesWithoutDoors = new HashSet<WallSide>();
            wallSidesWithoutDoors.Add(WallSide.Left);
            wallSidesWithoutDoors.Add(WallSide.Right);
            wallSidesWithoutDoors.Add(WallSide.Top);
            wallSidesWithoutDoors.Add(WallSide.Bottom);
            
            foreach (WallElement door in levelBlockInstance.Doors) {
                wallSidesWithoutDoors.Remove(door.side);
            }

            return new List<WallSide>(wallSidesWithoutDoors);
        }

        public static WallElement[] GetDoorsOnWallSide(this ILevelBlockInstance levelBlockInstance, WallSide side) {
            List<WallElement> doors = new List<WallElement>(levelBlockInstance.NumDoors);
            foreach (WallElement door in levelBlockInstance.Doors) {
                if (door.side == side) {
                    doors.Add(door);
                }
            }

            return doors.ToArray();
        }
    }
}