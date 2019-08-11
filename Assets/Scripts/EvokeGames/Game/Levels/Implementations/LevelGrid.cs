using System.Collections.Generic;
using DefaultNamespace;
using EvokeGames.Game.Levels.Signals;
using EvokeGames.Game.Signaling;
using Sirenix.Utilities;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels.Implementations {
    /// <summary>
    /// For simplicity, this grid assumes equal tile sizes in X and Y,
    /// as well as equal tile sizes accross blocks.
    /// </summary>
    public class LevelGrid : ILevelGrid {
        private readonly ISignaler _signaler;
        private HashSet<string> _tiles = new HashSet<string>();

        public LevelGrid(ISignaler signaler) {
            _signaler = signaler;
        }

        public bool RegisterBlockInstance(ILevelBlockInstance blockInstance) {
            float xOffset = blockInstance.Transform.position.x -
                            blockInstance.NumTilesWidth * blockInstance.TileWidthSize / 2.0f;
            float yOffset = blockInstance.Transform.position.z -
                            blockInstance.NumTilesHeight * blockInstance.TileHeightSize / 2.0f;
            List<string> tilesToAdd = new List<string>();
            for (int y = 0; y < blockInstance.NumTilesHeight; y++) {
                for (int x = 0; x < blockInstance.NumTilesWidth; x++) {
                    float xPos = xOffset + x * blockInstance.TileWidthSize;
                    float yPos = yOffset + y * blockInstance.TileHeightSize;
                    string tileKey = GetTileKey(xPos, yPos);
                    if (_tiles.Contains(tileKey)) {
                        return false;
                    }

                    _signaler.FireSignal(new TileRegisteredSignal(blockInstance,
                                                                  new Vector2(xPos, yPos),
                                                                  blockInstance.TileWidthSize,
                                                                  blockInstance.TileHeightSize));
                    tilesToAdd.Add(tileKey);
                }
            }

            _tiles.AddRange(tilesToAdd);
            return true;
        }

        public void Clear() {
            _tiles.Clear();
        }

        private string GetTileKey(float x, float y) {
            return string.Format("{0:0.00},{1:0.00}", x, y);
        }
    }
}