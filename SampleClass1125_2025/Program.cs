using System.Diagnostics;
using System.Drawing;

namespace SampleClass1125_2025
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            DrawSystem drawSystem = new();
            Field field = new Field(25, 25);
            
            Game game = new Game(field, drawSystem);
            game.Start();
            Console.ReadLine();
        }
    }

}