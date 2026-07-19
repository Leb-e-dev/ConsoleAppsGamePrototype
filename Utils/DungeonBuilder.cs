using GamePrototype.Dungeon;

namespace GamePrototype.Utils
{
    public static class DungeonBuilder
    {
        public static IDungeonBuilder Builder { get; set; } = new EasyDungeonBuilder();

        public static DungeonRoom BuildDungeon()
        {
            return Builder.BuildDungeon();
        }
    }
}