using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public sealed class HardUnitFactory : IUnitFactory
    {
        public override Unit CreatePlayer(string name)
        {
            var player = new Player(name, 30, 30, 6);

            player.AddItemToInventory(new Weapon(12, 20, "Steel Sword"));
            player.AddItemToInventory(new Armour(15, 20, "Steel Armour"));
            player.AddItemToInventory(new HealthPotion("Potion"));

            return player;
        }

        public override Unit CreateGoblinEnemy()
        {
            return new Goblin("Hard Goblin", 30, 30, 5);
        }
    }
}