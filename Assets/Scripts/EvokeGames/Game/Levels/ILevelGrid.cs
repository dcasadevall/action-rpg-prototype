
namespace EvokeGames.Game.Levels {
    public interface ILevelGrid {
        bool RegisterBlockInstance(ILevelBlockInstance blockInstance);
        void Clear();
    }
}