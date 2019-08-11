using System;
using System.Collections.Generic;
using EvokeGames.Game.Utils;
using EvokeGames.Math.Random;
using UnityEngine;

namespace EvokeGames.Game.Levels {
    public class LevelBlockBuilder {
        private readonly IPrefabReference _levelBlockPrefab;
        private Transform _rootTransform;
        private ILevelBlockInstance _connectedBlock;
        private WallElement _connectingDoor;
        private IRandomProvider _randomProvider;
        
        public LevelBlockBuilder(IRandomProvider _randomProvider, IPrefabReference levelBlockPrefab) {
            _levelBlockPrefab = levelBlockPrefab;
            this._randomProvider = _randomProvider;
        }

        public LevelBlockBuilder WithConnectedBlock(ILevelBlockInstance connectedBlock, WallElement connectingDoor) {
            _connectedBlock = connectedBlock;
            _connectingDoor = connectingDoor;
            
            return this;
        }

        public LevelBlockBuilder WithRootTransform(Transform rootTransform) {
            _rootTransform = rootTransform;
            
            return this;
        }

        public ILevelBlockInstance Build() {
            GameObject levelBlock = _levelBlockPrefab.Instantiate();
            ILevelBlockInstance levelBlockInstance = levelBlock.GetComponent<ILevelBlockInstance>();
            levelBlock.transform.SetParent(_rootTransform, worldPositionStays: false);
            levelBlockInstance.HandleSpawn();

            if (_connectedBlock != null) {
                ConnectToAdjacentBlock(_connectedBlock, levelBlockInstance);
            }

            return levelBlockInstance;
        }
        
        #region ConnectingBlock
        /// <summary>
        /// Connects the given parent block to the given new block instance.
        /// </summary>
        private void ConnectToAdjacentBlock(ILevelBlockInstance parentBlock, ILevelBlockInstance newLevelBlockInstance) {
            // First, find the position of the new block. This position is relative to connecting door.
            // Our X / Y offset changes based on the side we are connecting to.
            float xPosition = _connectingDoor.transform.localPosition.x;
            float yPosition = _connectingDoor.transform.localPosition.z;

            float xOffset = 0;
            float yOffset = 0;
            float numTiles = 0;
            float tileSize = 0;
            
            WallSide newBlockSide = WallSide.Invalid;
            switch (_connectingDoor.side) {
                case WallSide.Left:
                    newBlockSide = WallSide.Right;
                    xOffset = -(newLevelBlockInstance.TileWidthSize * newLevelBlockInstance.NumTilesWidth / 2.0f);
                    tileSize = newLevelBlockInstance.TileHeightSize;
                    numTiles = newLevelBlockInstance.NumTilesHeight;
                    break;
                case WallSide.Right:
                    newBlockSide = WallSide.Left;
                    xOffset = +(newLevelBlockInstance.TileWidthSize * newLevelBlockInstance.NumTilesWidth / 2.0f);
                    tileSize = newLevelBlockInstance.TileHeightSize;
                    numTiles = newLevelBlockInstance.NumTilesHeight;
                    break;
                case WallSide.Top:
                    newBlockSide = WallSide.Bottom;
                    yOffset = +(newLevelBlockInstance.TileHeightSize * newLevelBlockInstance.NumTilesHeight / 2.0f);
                    tileSize = newLevelBlockInstance.TileWidthSize;
                    numTiles = newLevelBlockInstance.NumTilesWidth;
                    break;
                case WallSide.Bottom:
                    newBlockSide = WallSide.Top;
                    yOffset = -(newLevelBlockInstance.TileHeightSize * newLevelBlockInstance.NumTilesHeight / 2.0f);
                    tileSize = newLevelBlockInstance.TileWidthSize;
                    numTiles = newLevelBlockInstance.NumTilesWidth;
                    break;
            }
            
            WallElement doorInNewBlock = CreateOrFindDoorCandidate(newLevelBlockInstance, newBlockSide, _connectingDoor);
            
            // How far is the chosen door index from the center
            float newDoorDistanceToOrigin = doorInNewBlock.tileIndex * tileSize + tileSize / 2.0f;
            float distanceToNewBlockCenter = tileSize * numTiles / 2.0f;
            float doorOffsetToCenter = distanceToNewBlockCenter - newDoorDistanceToOrigin;
            xOffset += newBlockSide == WallSide.Left || newBlockSide == WallSide.Right ? 0 : doorOffsetToCenter;
            yOffset += newBlockSide == WallSide.Top || newBlockSide == WallSide.Bottom ? 0 : doorOffsetToCenter;
            
            newLevelBlockInstance.Transform.SetParent(parentBlock.Transform, worldPositionStays: false);
            newLevelBlockInstance.Transform.localPosition = new Vector3(xPosition + xOffset, 
                                                                        _connectingDoor.transform.localPosition.y, 
                                                                        yPosition + yOffset);
        }

        private WallElement CreateOrFindDoorCandidate(ILevelBlockInstance levelBlockInstance, WallSide side, WallElement connectingDoor) {
            // If a door already exists, select that one, then block all the other doors in that side.
            // TODO: Multiple doors in one wall. For now, just block those.
            WallElement[] existingDoors = levelBlockInstance.GetDoorsOnWallSide(side);
            if (existingDoors.Length > 0) {
                throw new Exception("Case with existing doors not handled");
            }

            // If the door does not exist, create it at a random tile:
            int numTiles = side == WallSide.Left || side == WallSide.Right ? levelBlockInstance.NumTilesHeight : levelBlockInstance.NumTilesWidth;
            //int tileIndex = this._randomProvider.GetRandomIntegerInRange(0, numTiles);
            
            // Pick middle door for now
            int tileIndex = 0;
            if (numTiles % 2 == 0) {
                tileIndex = _randomProvider.GetRandomIntegerInRange(numTiles / 2, numTiles / 2 + 1);
            } else {
                tileIndex = numTiles / 2;
            }
            return levelBlockInstance.MakeDoor(side, tileIndex, connectingDoor);
        }
        #endregion
    }
}