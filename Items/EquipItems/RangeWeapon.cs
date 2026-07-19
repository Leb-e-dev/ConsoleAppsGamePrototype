using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public sealed class RangeWeapon : EquipItem
    {
        public uint Damage { get; }

        public override EquipSlot Slot => EquipSlot.RangeWeapon;

        public RangeWeapon(string name, uint damage = 8, uint durability = 12)
            : base(durability, name)
        {
            Damage = damage;
        }
    }
}