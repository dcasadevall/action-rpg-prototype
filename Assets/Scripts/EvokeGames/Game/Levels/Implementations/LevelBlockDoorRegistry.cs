using System;
using Boo.Lang;
using Castle.Core.Internal;
using EvokeGames.Linq;

namespace EvokeGames.Game.Levels.Implementations {
    [Serializable]
    public class LevelBlockDoorRegistry {
        public List<LevelBlockDoor> doors = new List<LevelBlockDoor>();

        public WallElement this[WallElement wallElement] {
            get {
                return doors.GetWhereEnumerable(blockDoor => blockDoor.placeholderWallElement == wallElement)
                            .Select(blockDoor => blockDoor.doorWallElement).TakeFirst();
            }
            set {
                LevelBlockDoor levelBlockDoor = doors
                                              .GetWhereEnumerable(blockDoor =>
                                                                      blockDoor.placeholderWallElement == wallElement)
                                              .TakeFirst();
                if (levelBlockDoor == null) {
                    levelBlockDoor = new LevelBlockDoor();
                    levelBlockDoor.placeholderWallElement = wallElement;
                    doors.Add(levelBlockDoor);
                }

                levelBlockDoor.doorWallElement = value;
            }
        }

        public void Remove(WallElement door) {
            doors = doors.FindAll(blockDoor => blockDoor.placeholderWallElement != door);
        }

        public bool ContainsKey(WallElement wallElement) {
            return doors.FindAll(blockDoor => blockDoor.placeholderWallElement == wallElement).Count > 0;
        }
    }
}