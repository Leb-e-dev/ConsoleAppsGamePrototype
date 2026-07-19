using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;

namespace GamePrototype.Utils
{
    public sealed class HardDungeonBuilder : IDungeonBuilder
    {
        public override DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");

            var monster1 = new DungeonRoom("Goblin Camp", UnitFactoryDemo.CreateGoblinEnemy());

            var monster2 = new DungeonRoom("Dark Hall", UnitFactoryDemo.CreateGoblinEnemy());

            var loot = new DungeonRoom("Treasure", new Gold());

            var stone = new DungeonRoom("Workshop", new Grindstone("Stone"));

            var finalRoom = new DungeonRoom("Final", new Grindstone("Legend Stone"));

            enter.TrySetDirection(Direction.Right, monster1);
            enter.TrySetDirection(Direction.Left, loot);

            monster1.TrySetDirection(Direction.Forward, monster2);

            loot.TrySetDirection(Direction.Forward, stone);

            monster2.TrySetDirection(Direction.Forward, finalRoom);
            stone.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}