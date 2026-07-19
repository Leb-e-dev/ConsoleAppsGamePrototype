using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;

namespace GamePrototype.Utils
{
    public sealed class EasyDungeonBuilder : IDungeonBuilder
    {
        public override DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", UnitFactoryDemo.CreateGoblinEnemy());
            var lootRoom = new DungeonRoom("Loot", new Gold());
            var finalRoom = new DungeonRoom("Final", new Grindstone("Stone"));

            enter.TrySetDirection(Direction.Forward, monsterRoom);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}