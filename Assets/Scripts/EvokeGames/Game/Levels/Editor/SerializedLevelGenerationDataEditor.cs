using EvokeGames.Game.Levels.Serialized;
using EvokeGames.Util.Editor;
using UnityEditor;

namespace EvokeGames.Game.Levels.Editor {
    public class SerializedLevelGenerationDataEditor {
        [MenuItem("Assets/Create/SeriaizedLevelGenerationData")]
        public static void CreateAsset() {
            ScriptableObjectUtil.CreateAsset<SerializedLevelGenerationData>();
        }
    }
}

