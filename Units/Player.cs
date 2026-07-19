using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {            
        }

        public override uint GetUnitDamage()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item)
                && item is Weapon weapon
                && !weapon.IsBroken)
            {
                weapon.ReduceDurability(1);

                Console.WriteLine($"Weapon durability: {weapon.Durability}");
                return BaseDamage + weapon.Damage;
            }
            if (_equipment.TryGetValue(EquipSlot.RangeWeapon, out var rangeItem)
                && rangeItem is RangeWeapon bow
                && !bow.IsBroken)
            {
                bow.ReduceDurability(1);

                Console.WriteLine($"Range weapon durability: {bow.Durability}");

                return BaseDamage + bow.Damage;
            }

            return BaseDamage;
        }

        public override void HandleCombatComplete()
        {
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                if (items[i] is EconomicItem economicItem) 
                {
                    UseEconomicItem(economicItem);
                    Inventory.TryRemove(items[i]);
                }
            }
        }

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem)
            {
                Equip(equipItem);
                return;
            }

            base.AddItemToInventory(item);
        }

        private void UseEconomicItem(EconomicItem economicItem)
        {
            switch (economicItem)
            {
                case HealthPotion potion:
                    Health += potion.HealthRestore;
                    break;

                case Grindstone:

                    foreach (var equip in _equipment.Values)
                    {
                        equip.Repair(Grindstone.RepairAmount);
                    }

                    ConsoleHelper.Success("Equipment repaired.");

                    break;
            }
        }

        public void Equip(EquipItem item)
        {
            if (_equipment.TryGetValue(item.Slot, out var current))
            {
                Console.WriteLine();
                Console.WriteLine($"Current: {current.Name}");
                Console.WriteLine($"New: {item.Name}");
                Console.Write("Replace? (Y/N): ");

                if (Console.ReadLine()?.ToUpper() != "Y")
                    return;

                ConsoleHelper.Warning($"{current.Name} replaced.");
            }

            _equipment[item.Slot] = item;

            ConsoleHelper.Success($"{item.Name} equipped.");
        }

        protected override uint CalculateAppliedDamage(uint damage)
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var item)
                && item is Armour armour
                && !armour.IsBroken)
            {
                damage -= (uint)(damage * (armour.Defence / 100f));

                armour.ReduceDurability(1);

                Console.WriteLine($"Armour durability: {armour.Durability}");
            }
            if (_equipment.TryGetValue(EquipSlot.Helmet, out var helmetItem)
                && helmetItem is Helmet helmet
                && !helmet.IsBroken)
            {
                damage -= (uint)(damage * (helmet.Defence / 100f));

                helmet.ReduceDurability(1);

                Console.WriteLine($"Helmet durability: {helmet.Durability}");
            }

            return damage;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();

            sb.AppendLine("========================================");
            sb.AppendLine("               PLAYER");
            sb.AppendLine("========================================");
            sb.AppendLine();

            sb.AppendLine($"Name   : {Name}");
            sb.AppendLine($"Health : {GetBar(Health, MaxHealth)} {Health}/{MaxHealth}");
            sb.AppendLine();

            sb.AppendLine("Equipment");

            foreach (var pair in _equipment)
            {
                switch (pair.Value)
                {
                    case Weapon weapon:
                        sb.AppendLine($"  {pair.Key,-12} : {weapon.Name}  DMG:{weapon.Damage}  DUR:{weapon.Durability}");
                        break;

                    case RangeWeapon bow:
                        sb.AppendLine($"  {pair.Key,-12} : {bow.Name}  DMG:{bow.Damage}  DUR:{bow.Durability}");
                        break;

                    case Armour armour:
                        sb.AppendLine($"  {pair.Key,-12} : {armour.Name}  DEF:{armour.Defence}%  DUR:{armour.Durability}");
                        break;

                    case Helmet helmet:
                        sb.AppendLine($"  {pair.Key,-12} : {helmet.Name}  DEF:{helmet.Defence}%  DUR:{helmet.Durability}");
                        break;
                }
            }

            sb.AppendLine();
            sb.AppendLine("Inventory");

            if (Inventory.Items.Count == 0)
            {
                sb.AppendLine("  Empty");
            }
            else
            {
                foreach (var item in Inventory.Items)
                {
                    sb.AppendLine($"  • {item.Name} x{item.Amount}");
                }
            }

            sb.AppendLine();
            sb.AppendLine("========================================");

            return sb.ToString();
        }

        private string GetBar(uint hp, uint max)
        {
            const int width = 20;

            int filled = (int)Math.Round((double)hp / max * width);

            return "[" +
                   new string('█', filled) +
                   new string('░', width - filled) +
                   "]";
        }
    }
}
