using System.Collections.Generic;
using DefaultNamespace;
using Sirenix.Utilities;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels.Implementations {
    /// <summary>
    /// For simplicity, this grid assumes equal tile sizes in X and Y,
    /// as well as equal tile sizes accross blocks.
    /// </summary>
    public class LevelGrid : ILevelGrid {
        private HashSet<string> _tiles = new HashSet<string>();
        private readonly bool _isDebug;

        public LevelGrid([Inject(Id = "DebugGrid")] bool isDebug) {
            _isDebug = isDebug;
        }
        
        public bool RegisterBlockInstance(ILevelBlockInstance blockInstance) {
            float xOffset = blockInstance.Transform.position.x - blockInstance.NumTilesWidth * blockInstance.TileWidthSize / 2.0f;
            float yOffset = blockInstance.Transform.position.z - blockInstance.NumTilesHeight * blockInstance.TileHeightSize / 2.0f;
            List<string> tilesToAdd = new List<string>();
            for (int y = 0; y < blockInstance.NumTilesHeight; y++) {
                for (int x = 0; x < blockInstance.NumTilesWidth; x++) {
                    float xPos = xOffset + x * blockInstance.TileWidthSize;
                    float yPos = yOffset + y * blockInstance.TileHeightSize;
                    string tileKey = GetTileKey(xPos, yPos);
                    if (_tiles.Contains(tileKey)) {
                        return false;
                    }

                    tilesToAdd.Add(tileKey);
                    if (_isDebug) {
                        GameObject gridElement = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        gridElement.transform.localScale = Vector3.right * blockInstance.TileWidthSize +
                                                           Vector3.forward * blockInstance.TileHeightSize;
                        gridElement.transform.localScale *= 0.95f;
                        Transform gridDebugRoot = blockInstance.Transform.parent.Find("Grid");
                        if (gridDebugRoot == null) {
                            gridDebugRoot = new GameObject("Grid").transform;
                            gridDebugRoot.transform.parent = blockInstance.Transform.parent;
                        }

                        gridElement.transform.position = new Vector3(xPos, 30, yPos);
                        gridElement.name = string.Format("Grid: {0}, {1}", xPos, yPos);
                        gridElement.transform.SetParent(gridDebugRoot);
                    } else {
                        Transform gridDebugRoot = blockInstance.Transform.parent.Find("Grid");
                        if (gridDebugRoot != null) {
                            for (int i = 0; i < gridDebugRoot.childCount; i++) {
                                if (Application.isPlaying) {
                                    Object.Destroy(gridDebugRoot.GetChild(i).gameObject);
                                } else {
                                    Object.DestroyImmediate(gridDebugRoot.GetChild(i).gameObject);
                                }
                            }
                        }
                    }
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