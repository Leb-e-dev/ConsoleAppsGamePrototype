using GamePrototype.Combat;
using GamePrototype.Dungeon;
using GamePrototype.Units;
using GamePrototype.Utils;

namespace GamePrototype.Game
{
    public sealed class GameLoop
    {
        private Unit _player;
        private DungeonRoom _dungeon;
        private readonly CombatManager _combatManager = new CombatManager();

        public void StartGame()
        {
            Initialize();

            Console.WriteLine();
            Console.WriteLine("==========================");
            ConsoleHelper.Header("ENTERING THE DUNGEON");
            Console.WriteLine("==========================");
            Console.WriteLine();

            StartGameLoop();
        }

        #region Game Loop

        private void Initialize()
        {
            ConsoleHelper.Header("WELCOME PLAYER");
            Console.WriteLine();

            Console.WriteLine("Choose difficulty:");
            Console.WriteLine("1 - Easy");
            Console.WriteLine("2 - Hard");

            while (true)
            {
                switch (Console.ReadLine())
                {
                    case "1":

                        UnitFactoryDemo.Factory = new EasyUnitFactory();
                        DungeonBuilder.Builder = new EasyDungeonBuilder();

                        break;

                    case "2":

                        UnitFactoryDemo.Factory = new HardUnitFactory();
                        DungeonBuilder.Builder = new HardDungeonBuilder();

                        break;

                    default:

                        Console.WriteLine("Wrong choice.");
                        continue;
                }

                break;
            }

            Console.WriteLine();

            _dungeon = DungeonBuilder.BuildDungeon();

            Console.WriteLine("Enter your name");

            _player = UnitFactoryDemo.CreatePlayer(Console.ReadLine());

            Console.WriteLine($"Hello {_player.Name}");
        }

        private void StartGameLoop()
        {
            var currentRoom = _dungeon;

            while (!currentRoom.IsFinal)
            {
                Console.WriteLine();
                Console.WriteLine("==========================");
                Console.WriteLine($"Entered room: {currentRoom.Name}");
                Console.WriteLine("==========================");

                StartRoomEncounter(currentRoom, out var success);

                if (!success)
                {
                    ConsoleHelper.Error("GAME OVER");
                    return;
                }

                DisplayRouteOptions(currentRoom);

                while (true)
                {
                    if (Enum.TryParse(Console.ReadLine(), true, out Direction direction)
                        && currentRoom.Rooms.ContainsKey(direction))
                    {
                        currentRoom = currentRoom.Rooms[direction];
                        break;
                    }

                    Console.WriteLine("Wrong direction!");
                }
            }

            Console.WriteLine();
            Console.WriteLine("==========================");
            ConsoleHelper.Success($"Congratulations {_player.Name}!");
            Console.WriteLine("==========================");
            Console.WriteLine(_player);
        }

        private void StartRoomEncounter(DungeonRoom currentRoom, out bool success)
        {
            success = true;

            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine(currentRoom.Name.ToUpper());
            Console.WriteLine("====================================");
            Console.WriteLine();

            if (currentRoom.Loot != null)
            {
                ConsoleHelper.Loot($"Loot found: {currentRoom.Loot.Name}");
                _player.AddItemToInventory(currentRoom.Loot);
            }

            if (currentRoom.Enemy != null)
            {
                Console.WriteLine($"Enemy: {currentRoom.Enemy.Name}");

                if (_combatManager.StartCombat(_player, currentRoom.Enemy) == _player)
                {
                    _player.HandleCombatComplete();
                    LootEnemy(currentRoom.Enemy);
                }
                else
                {
                    success = false;
                }
            }

            void LootEnemy(Unit enemy)
            {
                _player.AddItemsFromUnitToInventory(enemy);
            }
        }

        private void DisplayRouteOptions(DungeonRoom currentRoom)
        {
            Console.WriteLine();
            Console.WriteLine("Available directions:");

            foreach (var room in currentRoom.Rooms)
            {
                Console.WriteLine($"[{(int)room.Key}] {room.Key}");
            }

            Console.Write("> ");
        }

        #endregion
    }
}