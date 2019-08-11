using System.Collections.Generic;
using EvokeGames.Debug;
using EvokeGames.Game.Levels.Layout;
using EvokeGames.Game.Levels.Prototype;
using EvokeGames.Game.Utils;
using EvokeGames.Math;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace EvokeGames.Game.Levels.Implementations {
    public class LevelBlockBehaviour : MonoBehaviour, ILevelBlockInstance {
        [SerializeField]
        [DisableIf("HasLevelBlockGenerator")]
        private LevelBlockDoorRegistry _doorRegistry = new LevelBlockDoorRegistry();

        [SerializeField]
        [DisableIf("HasLevelBlockGenerator")]
        private LevelBlockSideRegistry _sideRegistry = new LevelBlockSideRegistry();

        private string InfoMessage {
            get {
                if (!HasLevelBlockGenerator) {
                    return "Tip: Add a LevelBlockGeneratingBehaviour to automatically generate a room";
                }

                return "This is an automatically generated class.\n" +
                       "Use the LevelBlockGeneratingBehaviour to configure it.\n" +
                       "If you want to use a custom prefab, remove the LevelBlockGeneratingBehaviour component.";
            }
        }

        [BoxGroup("$InfoMessage")]
        [HideIf("HasLevelBlockGenerator")]
        public GameObject doorPrefab;

        private IPrefabReference DoorPrefabReference {
            get {
                return new GameObjectPrefabReference(doorPrefab);
            }
        }

        public int NumDoors {
            get {
                return _doorRegistry.doors.Count;
            }
        }

        public IEnumerable<WallElement> Doors {
            get {
                foreach (var blockDoor in _doorRegistry.doors) {
                    yield return blockDoor.doorWallElement;
                }
            }
        }
        
        public WallElement FirstConnectedDoor { get; private set; }

        [BoxGroup("$InfoMessage")]
        [HideIf("HasLevelBlockGenerator")]
        public int numTilesWidth;

        public int NumTilesWidth {
            get {
                return numTilesWidth;
            }
        }

        [BoxGroup("$InfoMessage")]
        [HideIf("HasLevelBlockGenerator")]
        public int numTilesHeight;

        public int NumTilesHeight {
            get {
                return numTilesHeight;
            }
        }

        [BoxGroup("$InfoMessage")]
        [HideIf("HasLevelBlockGenerator")]
        public int tileWidthSize;

        public int TileWidthSize {
            get {
                return tileWidthSize;
            }
        }

        [BoxGroup("$InfoMessage")]
        [HideIf("HasLevelBlockGenerator")]
        public int tileHeightSize;

        public int TileHeightSize {
            get {
                return tileHeightSize;
            }
        }

        // This is getting messy. Only used by protoype generator
        [HideInInspector]
        public Transform wallRoot;

        public Transform Transform {
            get {
                return transform;
            }
        }

        private bool HasLevelBlockGenerator {
            get {
                return GetComponent<LevelBlockGeneratingBehaviour>() != null;
            }
        }

        public TransformData TransformDataForWallElement(WallSide side, int tileIndex) {
            float zeroX = -(numTilesWidth * tileWidthSize / 2.0f) + tileWidthSize / 2.0f;
            float zeroY = -(numTilesHeight * tileHeightSize / 2.0f) + tileHeightSize / 2.0f;

            float xPosition = 0;
            float yPosition = 0;
            float angle = 0;
            if (side == WallSide.Left) {
                angle = 90;
                xPosition = -(tileWidthSize / 2.0f);
                yPosition = tileIndex * tileHeightSize;
            }

            if (side == WallSide.Right) {
                angle = 270;
                xPosition = (numTilesWidth - 1) * tileWidthSize + tileWidthSize / 2.0f;
                yPosition = tileIndex * tileHeightSize;
            }

            if (side == WallSide.Top) {
                angle = 180;
                yPosition = (numTilesHeight - 1) * tileHeightSize + tileHeightSize / 2.0f;
                xPosition = tileIndex * tileWidthSize;
            }

            if (side == WallSide.Bottom) {
                angle = 0;
                yPosition = -(tileHeightSize / 2.0f);
                xPosition = tileIndex * tileWidthSize;
            }

            Vector3 position = new Vector3(zeroX + xPosition, 0, zeroY + yPosition);
            Vector3 rotationEuler = new Vector3(0, angle, 0);
            return new TransformData(position, Quaternion.Euler(rotationEuler));
        }

        // TODO: Pass parent?
        public WallElement MakeDoor(WallSide side, int tileIndex, WallElement doorFromOtherBlock) {
            GameObject instantiatedDoor = DoorPrefabReference.Instantiate();
            WallElement wallElement =
                new WallElement(tileIndex, side, WallElementType.Door, instantiatedDoor.transform);
            if (!AddDoor(wallElement)) {
                // TODO: Pooling
                if (Application.isPlaying) {
                    Destroy(instantiatedDoor);
                } else {
                    DestroyImmediate(instantiatedDoor);
                }

                return WallElement.Empty;
            }

            TransformData transformData = TransformDataForWallElement(side, tileIndex);
            instantiatedDoor.transform.SetParent(wallRoot);
            instantiatedDoor.transform.localPosition = transformData.position;
            instantiatedDoor.transform.localRotation = transformData.rotation;
            WallElement door = new WallElement(tileIndex, side, WallElementType.Door, instantiatedDoor.transform);
            if (FirstConnectedDoor == null) {
                FirstConnectedDoor = door;
            }

            return door;
        }

        public void BlockDoor(WallElement door) {
            door.transform.gameObject.SetActive(true);
            _doorRegistry.Remove(door);

            // TODO: Pooling
            if (Application.isPlaying) {
                Destroy(door.transform.gameObject);
            } else {
                DestroyImmediate(door.transform.gameObject);
            }
        }

        private WallElement GetDoor(WallSide side, int tileIndex) {
            if (!_doorRegistry.ContainsKey(_sideRegistry[side].wallElements[tileIndex])) {
                return WallElement.Empty;
            }

            return _doorRegistry[_sideRegistry[side].wallElements[tileIndex]];
        }

        public void HandleSpawn() {
            GetComponent<LayoutSpawner>()?.SpawnLayout(transform);
        }

        public void Destroy() {
            if (Application.isPlaying) {
                Destroy(gameObject);
            } else {
                DestroyImmediate(gameObject);
            }
        }

        // The methods below will be used when generating this behaviour. Not exposed in the interface
        // TODO: LevelGeneratingInterface

        #region Editor / Internal Methods

        /// <summary>
        /// Specifies that an existing transform will be used as a door in the given WallElement space
        /// </summary>
        /// <param name="door"></param>
        /// <returns></returns>
        public bool AddDoor(WallElement door) {
            if (_doorRegistry.ContainsKey(_sideRegistry[door.side].wallElements[door.tileIndex])) {
                EvokeDebug.Log("Door already present: {0}, {1}", door.side.ToString(), door.tileIndex);
                return false;
            }

            if (door.tileIndex >= _sideRegistry[door.side].wallElements.Length) {
                EvokeDebug.LogError("Door is out of bounds: {0}, {1}", door.side.ToString(), door.tileIndex);
                return false;
            }

            if (_sideRegistry[door.side].wallElements[door.tileIndex].type == WallElementType.Door) {
                EvokeDebug.LogError("Wall tile already contains door: {0}, {1}", door.side.ToString(), door.tileIndex);
                return false;
            }

            // TODO: Pooling
            if (Application.isPlaying) {
                Destroy(_sideRegistry[door.side].wallElements[door.tileIndex].transform.gameObject);
            } else {
                DestroyImmediate(_sideRegistry[door.side].wallElements[door.tileIndex].transform.gameObject);
            }

            _doorRegistry[_sideRegistry[door.side].wallElements[door.tileIndex]] = door;
            return true;
        }

        /// <summary>
        /// Specifies that an existing transform will be used as wall tile in the given WallElement space
        /// </summary>
        /// <param name="wallTile"></param>
        public void SetWallTile(WallElement wallTile) {
            if (!_sideRegistry.ContainsKey(wallTile.side)) {
                int size = wallTile.side == WallSide.Bottom ||
                           wallTile.side == WallSide.Top
                    ? numTilesWidth
                    : numTilesHeight;

                _sideRegistry[wallTile.side] = new LevelBlockSide(size, wallTile.side);
            }

            if (wallTile.tileIndex >= _sideRegistry[wallTile.side].wallElements.Length) {
                EvokeDebug.LogError("Tile is out of bounds: {0}, {1}", wallTile.side.ToString(), wallTile.tileIndex);
                return;
            }

            if (_sideRegistry[wallTile.side].wallElements[wallTile.tileIndex] != null) {
                EvokeDebug.LogError("Wall tile already contains an element: {0}, {1}, {2}",
                                    wallTile.side.ToString(),
                                    wallTile.tileIndex,
                                    wallTile.type.ToString());

                return;
            }

            _sideRegistry[wallTile.side].wallElements[wallTile.tileIndex] = wallTile;
        }

        #endregion
    }
}