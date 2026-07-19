using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public abstract class IUnitFactory
    {
        public abstract Unit CreatePlayer(string name);
        public abstract Unit CreateGoblinEnemy();
    }
}