using System;

namespace VideoGame
{
    public class Game
    {
        private string _title;
        private string _genre;
        private double _price;
        private double _rating;

        public string Title
        {
            get => _title;
            set => _title = value;
        }

        public string Genre
        {
            get => _genre;
            set => _genre = value;
        }

        public double Price
        {
            get => _price;
            set => _price = value;
        }

        public double Rating
        {
            get => _rating;
            set => _rating = value;
        }

        public Game(string title, string genre, double price, double rating)
        {
            _title = title;
            _genre = genre;
            _price = price;
            _rating = rating;
        }

        public void ShowGameInfo()
        {
            Console.WriteLine("=== Game Info ===");
            Console.WriteLine("Title : " + Title);
            Console.WriteLine("Genre : " + Genre);
            Console.WriteLine("Price : " + Price + " EUR");
            Console.WriteLine("Rating: " + Rating + "/10");
        }

        public void ApplyDiscount(double percent)
        {
            if (percent <= 0 || percent > 100)
            {
                Console.WriteLine("Invalid discount percentage.");
                return;
            }

            Price = Price - (Price * (percent / 100.0));
            Price = Math.Round(Price, 2);
            Console.WriteLine("Discount of " + percent + "% applied! New price for " + Title + ": " + Price + " EUR");
        }

        public string EvaluateGame()
        {
            if (Rating >= 8.5)
            {
                return Title + " is a must-play masterpiece!";
            }
            else if (Rating >= 6.0)
            {
                return Title + " is a solid game.";
            }
            else
            {
                return Title + " is an average game.";
            }
        }
    }
}
