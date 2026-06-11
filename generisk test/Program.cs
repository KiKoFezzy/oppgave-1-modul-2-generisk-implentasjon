using System;
using System.Collections.Generic;

namespace CinemaTicketSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Setup Movies and Prices (using local prices e.g., ODEON / Filmsentret Charlie)
            Dictionary<string, Movie> movies = new Dictionary<string, Movie>()
            {
                { "1", new Movie("Action Blockbuster", 18, 175.00) },
                { "2", new Movie("Family Animation", 6, 110.00) },
                { "3", new Movie("Classic Drama", 12, 145.00) }
            };

            Console.WriteLine("Welcome to the Cinema!");
            Console.WriteLine("Select a movie to watch:");
            foreach (var movie in movies)
            {
                Console.WriteLine($"[{movie.Key}] {movie.Value.Title} (Age: {movie.Value.AgeRestriction}+) - {movie.Value.Price} NOK");
            }

            // 2. Movie Selection & Age Restriction Check
            Movie selectedMovie = null;
            while (selectedMovie == null)
            {
                Console.Write("Enter movie number: ");
                string movieChoice = Console.ReadLine();
                if (movies.ContainsKey(movieChoice))
                {
                    selectedMovie = movies[movieChoice];
                }
                else
                {
                    Console.WriteLine("Invalid selection. Try again.");
                }
            }

            Console.Write("Enter your actual age: ");
            int userAge = Convert.ToInt32(Console.ReadLine());

            if (userAge < selectedMovie.AgeRestriction)
            {
                Console.WriteLine($"Access Denied! You are {userAge}, but this movie requires you to be at least {selectedMovie.AgeRestriction}.");
                return; // Exit program
            }
            Console.WriteLine("Access Granted! Proceeding to snacks.");

            // 3. Snacks & Candy Ordering
            Dictionary<string, Snack> candyMenu = new Dictionary<string, Snack>()
            {
                { "1", new Snack("Large Popcorn", 80.00) },
                { "2", new Snack("Soda", 45.00) },
                { "3", new Snack("Candy Bag", 55.00) }
            };

            double totalSnackPrice = 0;
            bool orderingSnacks = true;

            while (orderingSnacks)
            {
                Console.WriteLine("\n--- Snack Menu ---");
                foreach (var snack in candyMenu)
                {
                    Console.WriteLine($"[{snack.Key}] {snack.Value.Name} - {snack.Value.Price} NOK");
                }
                Console.WriteLine("[0] Finish & Checkout");

                Console.Write("Select a snack to add (or 0 to finish): ");
                string snackChoice = Console.ReadLine();

                if (snackChoice == "0")
                {
                    orderingSnacks = false;
                }
                else if (candyMenu.ContainsKey(snackChoice))
                {
                    totalSnackPrice += candyMenu[snackChoice].Price;
                    Console.WriteLine($"Added {candyMenu[snackChoice].Name}.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }

            // 4. Receipt / Final Total
            double grandTotal = selectedMovie.Price + totalSnackPrice;
            Console.WriteLine("\n==============================");
            Console.WriteLine("         RECEIPT             ");
            Console.WriteLine("==============================");
            Console.WriteLine($"Movie: {selectedMovie.Title}");
            Console.WriteLine($"Ticket Price: {selectedMovie.Price} NOK");
            Console.WriteLine($"Snacks Total: {totalSnackPrice} NOK");
            Console.WriteLine("------------------------------");
            Console.WriteLine($"GRAND TOTAL: {grandTotal} NOK");
            Console.WriteLine("==============================");
        }
    }

    class Movie
    {
        public string Title { get; set; }
        public int AgeRestriction { get; set; }
        public double Price { get; set; }

        public Movie(string title, int ageRestriction, double price)
        {
            Title = title;
            AgeRestriction = ageRestriction;
            Price = price;
        }
    }

    class Snack
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Snack(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
}
