using GamePrototype.Units;
using GamePrototype.Utils;

namespace GamePrototype.Combat
{
    public sealed class CombatManager
    {
        private readonly Random _random = new();

        public Unit StartCombat(Unit player, Unit enemy)
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("             BATTLE");
            Console.ResetColor();
            Console.WriteLine("====================================");
            Console.WriteLine();

            return PlayCombatRoutine(player, enemy);
        }

        private Unit PlayCombatRoutine(Unit player, Unit enemy)
        {
            while (player.Health > 0 && enemy.Health > 0)
            {
                PrintHealth(player, enemy);

                Console.WriteLine();
                Console.WriteLine("1 - Rock");
                Console.WriteLine("2 - Paper");
                Console.WriteLine("3 - Scissors");
                Console.Write("> ");

                if (Enum.TryParse(Console.ReadLine(), out RockPaperScissors input))
                {
                    HandleCombatInput(player, enemy, input);
                }
                else
                {
                    Console.WriteLine("Wrong input.");
                }

                Console.WriteLine();
            }

            return player.Health > 0 ? player : enemy;
        }

        private void HandleCombatInput(Unit player, Unit enemy, RockPaperScissors playerInput)
        {
            var enemyInput = (RockPaperScissors)_random.Next(1, 4);

            Console.WriteLine();
            Console.WriteLine($"You:   {playerInput}");
            Console.WriteLine($"Enemy: {enemyInput}");
            Console.WriteLine();

            switch (playerInput)
            {
                case RockPaperScissors.Rock when enemyInput == RockPaperScissors.Scissors:
                case RockPaperScissors.Scissors when enemyInput == RockPaperScissors.Paper:
                case RockPaperScissors.Paper when enemyInput == RockPaperScissors.Rock:

                    ConsoleHelper.Success("YOU WIN THE ROUND!");
                    ApplyDamage(player, enemy);
                    break;

                case RockPaperScissors.Scissors when enemyInput == RockPaperScissors.Rock:
                case RockPaperScissors.Paper when enemyInput == RockPaperScissors.Scissors:
                case RockPaperScissors.Rock when enemyInput == RockPaperScissors.Paper:

                    ConsoleHelper.Error("ENEMY WINS THE ROUND!");
                    ApplyDamage(enemy, player);
                    break;

                default:

                    ConsoleHelper.Warning("DRAW!");
                    break;
            }
        }

        private void ApplyDamage(Unit attacker, Unit defender)
        {
            uint before = defender.Health;

            defender.ApplyDamage(attacker.GetUnitDamage());

            Console.WriteLine();
            Console.WriteLine($"{attacker.Name} attacks {defender.Name}");

            Console.WriteLine($"Damage: {before - defender.Health}");

            if (defender.Health == 0)
            {
                Console.WriteLine();
                ConsoleHelper.Success($"{defender.Name} has fallen!");
            }
        }

        private void PrintHealth(Unit player, Unit enemy)
        {
            Console.WriteLine();

            Console.WriteLine($"{player.Name}");
            Console.WriteLine(GetBar(player.Health, player.MaxHealth));
            Console.WriteLine($"{player.Health}/{player.MaxHealth}");

            Console.WriteLine();

            Console.WriteLine($"{enemy.Name}");
            Console.WriteLine(GetBar(enemy.Health, enemy.MaxHealth));
            Console.WriteLine($"{enemy.Health}/{enemy.MaxHealth}");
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