using GamePrototype.Game;
using System.Text;

namespace GamePrototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.DarkRed;

            Console.WriteLine(@"   ____   ___  _   _ ____   ___  _     _____ ");
            Console.WriteLine(@"  / ___| / _ \| \ | / ___| / _ \| |   | ____|");
            Console.WriteLine(@" | |    | | | |  \| \___ \| | | | |   |  _|  ");
            Console.WriteLine(@" | |___ | |_| | |\  |___) | |_| | |___| |___ ");
            Console.WriteLine(@"  \____| \___/|_| \_|____/ \___/|_____|_____|");
            Console.WriteLine(@"");
            Console.WriteLine(@"  ____   ___   ____ _   _ _____ ");
            Console.WriteLine(@" |  _ \ / _ \ / ___| | | | ____|");
            Console.WriteLine(@" | |_) | | | | |  _| | | |  _|  ");
            Console.WriteLine(@" |  _ <| |_| | |_| | |_| | |___ ");
            Console.WriteLine(@" |_| \_\\___/ \____|\___/|_____|");

            Console.ResetColor();
            Console.WriteLine();

            new GameLoop().StartGame();
        }
    }
}