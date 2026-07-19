using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public sealed class Helmet : EquipItem
    {
        public uint Defence { get; }

        public override EquipSlot Slot => EquipSlot.Helmet;

        public Helmet(string name, uint defence = 3, uint durability = 10)
            : base(durability, name)
        {
            Defence = defence;
        }
    }
}