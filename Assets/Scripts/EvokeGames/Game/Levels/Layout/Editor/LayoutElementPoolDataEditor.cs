using EvokeGames.Game.Levels.Layout.LayoutElements;
using EvokeGames.Util.Editor;
using UnityEditor;

namespace EvokeGames.Game.Levels.Layout.Editor {
    public class LayoutElementPoolDataEditor {
        [MenuItem("Assets/Create/LayoutElementPoolData")]
        public static void CreateAsset() {
            ScriptableObjectUtil.CreateAsset<LayoutElementPoolData>();
        }
    }
}
