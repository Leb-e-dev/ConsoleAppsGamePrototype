using GamePrototype.Items.EconomicItems;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public abstract class EquipItem : Item
    {
        private readonly uint _maxDurability;

        public uint Durability { get; private set; }

        public override bool Stackable => false;

        public abstract EquipSlot Slot { get; }

        protected EquipItem(uint maxDurability, string name) : base(name)
        {
            _maxDurability = maxDurability;
            Durability = maxDurability;
        }

        public void ReduceDurability(uint delta)
        {
            Durability = delta >= Durability ? 0 : Durability - delta;
        }

        public void Repair(uint delta)
        {
            Durability = Math.Min(_maxDurability, Durability + delta);
        }

        public bool IsBroken => Durability == 0;
    }
}