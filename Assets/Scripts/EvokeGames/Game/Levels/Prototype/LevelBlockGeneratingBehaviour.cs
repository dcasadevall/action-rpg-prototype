using System;
using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Levels.Implementations;
using EvokeGames.Math;
using EvokeGames.Util;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EvokeGames.Game.Levels.Prototype {
	public class LevelBlockGeneratingBehaviour : MonoBehaviour {
		[Range(1, 10)]
		[Tooltip("How many tiles wide this block is. If the scene is X aligned, this is the tiles in the X axis.")]
		public int numTilesWidth = 1;
		
		[Range(1, 10)]
		[Tooltip("How many tiles tall this block is. If the Scene is Y aligned, this is the number of tiles in the Y axis.")]
		public int numTilesHeight = 1;
		
		[Tooltip("The width in unity units for each tile")]
		public int tileWidth = 5;
		
		[Tooltip("The height in unity units for each tile")]
		public int tileHeight = 5;

		[Required]
		[AssetsOnly]
		[Tooltip("Reference to the tile prefab used for the floor.")]
		public GameObject tilePrefab;
		
		[Required]
		[AssetsOnly]
		[Tooltip("A reference to a wall prefab. One of the sides can be culled our for performance if your camera is setup correctly.")]
		public GameObject wallPrefab;
		
		[Required]
		[AssetsOnly]
		[Tooltip("A reference to a door prefab, aligned to the left of the block. One of the sides can be culled dependeing on your camera.")]
		public GameObject doorPrefab;

		#region Generation
		[SerializeField]
		private Transform _wallTransformRoot;
		
		[Button(ButtonSizes.Medium)]
		public void Generate() {
			LevelBlockBehaviour existingBehaviour = GetComponent<LevelBlockBehaviour>();
			if (existingBehaviour != null) {
				DestroyImmediate(existingBehaviour);
			}
			
			// Clear child.
			for (int i = transform.childCount - 1; i >= 0; i--) {
				DestroyImmediate(transform.GetChild(i).gameObject);
			}
			
			// Generate Tiles
			GameObject tileRoot = new GameObject("Tiles");
			tileRoot.transform.SetParent(transform, worldPositionStays: false);
            for (int y = 0; y < numTilesHeight; y++) {
                for (int x = 0; x < numTilesWidth; x++) {
	                GenerateTile(x, y, tileRoot.transform);
	            }
			}
			
			// Generate Walls
			_wallTransformRoot = new GameObject("Walls").transform;
			_wallTransformRoot.SetParent(transform, worldPositionStays: false);
			
			// TODO: A different model with this data passed in
			LevelBlockBehaviour levelBlockBehaviour = gameObject.AddComponent<LevelBlockBehaviour>();
			levelBlockBehaviour.doorPrefab = doorPrefab;
			levelBlockBehaviour.numTilesWidth = numTilesWidth;
			levelBlockBehaviour.numTilesHeight = numTilesHeight;
			levelBlockBehaviour.tileWidthSize = tileWidth;
			levelBlockBehaviour.tileHeightSize = tileHeight;
			levelBlockBehaviour.wallRoot = _wallTransformRoot;

			foreach (WallSide side in Enum.GetValues(typeof(WallSide))) {
				switch (side) {
					case WallSide.Left:
						for (int y = 0; y < numTilesHeight; y++) {
							WallElement wallElement = GenerateWallElement(wallPrefab, side, tileIndex: y, parent: _wallTransformRoot);
							levelBlockBehaviour.SetWallTile(wallElement);
						}

						break;
					case WallSide.Right:
						for (int y = 0; y < numTilesHeight; y++) {
							WallElement wallElement = GenerateWallElement(wallPrefab, side, tileIndex: y, parent: _wallTransformRoot);
							levelBlockBehaviour.SetWallTile(wallElement);
						}

						break;
					case WallSide.Top:
						for (int x = 0; x < numTilesWidth; x++) {
							WallElement wallElement = GenerateWallElement(wallPrefab, side, tileIndex: x, parent: _wallTransformRoot);
							levelBlockBehaviour.SetWallTile(wallElement);
						}

						break;
					case WallSide.Bottom:
						for (int x = 0; x < numTilesWidth; x++) {
							WallElement wallElement = GenerateWallElement(wallPrefab, side, tileIndex: x, parent: _wallTransformRoot);
							levelBlockBehaviour.SetWallTile(wallElement);
						}
						
						break;
				}
			}
		}

		private void GenerateTile(int x, int y, Transform parent) {
			float zeroX = -(numTilesWidth * tileWidth / 2.0f) + tileWidth / 2.0f;
			float zeroY = -(numTilesHeight * tileHeight / 2.0f) + tileHeight / 2.0f;

			GameObject instantiatedTile = Instantiate(tilePrefab);
			instantiatedTile.transform.SetParent(parent);
			instantiatedTile.transform.localPosition = new Vector3(zeroX + x * tileWidth, 0, zeroY + y * tileHeight);
			instantiatedTile.name = string.Format("Tile. X: {0}. Y: {1}", x, y);
		}
		
		private WallElement GenerateWallElement(GameObject prefab, WallSide wallSide, int tileIndex, Transform parent) {
			ILevelBlockInstance levelBlockInstance = GetComponent<ILevelBlockInstance>();
			TransformData transformData = levelBlockInstance.TransformDataForWallElement(wallSide, tileIndex);

			GameObject instantiatedWall = Instantiate(prefab);
			instantiatedWall.transform.SetParent(parent);
			instantiatedWall.name = string.Format("{0} Wall. Index: {1}", wallSide.ToString(), tileIndex);
			instantiatedWall.transform.localPosition = transformData.position;
			instantiatedWall.transform.localRotation = transformData.rotation;

			return new WallElement(tileIndex, wallSide, WallElementType.Tile, instantiatedWall.transform);
		}
		#endregion

		#region Doors
		[Button(ButtonSizes.Medium)]
		private void AddRandomDoor() {
			if (!this.HasComponent<LevelBlockBehaviour>()) {
				EvokeDebug.LogError(AppLoggedFeature.Level,
									"LevelBlockBehaviour is unlinked from generator. Either generate it again or remove the generator and customize your block manually.");
				return;
			}
			
			HashSet<WallSide> availableSides = new HashSet<WallSide>();
			foreach (WallSide side in Enum.GetValues(typeof(WallSide))) {
				if (side == WallSide.Invalid) {
					continue;
				}
				
                availableSides.Add(side);
			}

			List<WallSide> sideList = new List<WallSide>(availableSides);
			int chosenIndex = UnityEngine.Random.Range(0, sideList.Count);
			WallSide chosenSide = sideList[chosenIndex];
			
			AddDoorToSide(chosenSide);
		}

		private void AddDoorToSide(WallSide chosenSide) {
			int tileIndex = 0;
			LevelBlockBehaviour levelBlockBehaviour = GetComponent<LevelBlockBehaviour>();
			switch (chosenSide) {
				case WallSide.Top:
				case WallSide.Bottom:
					tileIndex = UnityEngine.Random.Range(0, numTilesWidth);
					
					break;
				case WallSide.Left:
				case WallSide.Right:
					tileIndex = UnityEngine.Random.Range(0, numTilesHeight);
					
					break;
			}
			
            levelBlockBehaviour.MakeDoor(chosenSide, tileIndex, WallElement.Empty);
			
		}
		#endregion
	}
}
