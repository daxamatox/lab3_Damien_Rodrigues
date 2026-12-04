using System;

namespace VideoGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game outerWilds = new Game("Outer Wilds", "Exploration / Sci-Fi", 24.99, 9.5);

            outerWilds.ShowGameInfo();
            Console.WriteLine(outerWilds.EvaluateGame());

            Console.WriteLine();
            outerWilds.ApplyDiscount(20);
            outerWilds.ShowGameInfo();
        }
    }
}
