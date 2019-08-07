using EvokeGames.Game.Levels;

namespace DefaultNamespace {
    public interface ILevelGrid {
        bool RegisterBlockInstance(ILevelBlockInstance blockInstance);
        void Clear();
    }
}