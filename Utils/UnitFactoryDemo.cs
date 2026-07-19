using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public static class UnitFactoryDemo
    {
        public static IUnitFactory Factory { get; set; } = new EasyUnitFactory();

        public static Unit CreatePlayer(string name)
        {
            return Factory.CreatePlayer(name);
        }

        public static Unit CreateGoblinEnemy()
        {
            return Factory.CreateGoblinEnemy();
        }
    }
}