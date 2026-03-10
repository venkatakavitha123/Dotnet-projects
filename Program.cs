using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("cleandata_zomato.csv");

        var data = lines.Skip(1)
                        .Select(x => x.Split(','))
                        .Where(x => x.Length >= 12)
                        .ToList();

        Console.WriteLine("Total Restaurants: " + data.Count);
        Console.WriteLine();

        // Most Popular Restaurant (Votes)
        var mostVotes = data
            .Where(x => int.TryParse(x.Last(), out _))
            .OrderByDescending(x => int.Parse(x.Last()))
            .First();

        Console.WriteLine("Most Popular Restaurant:");
        Console.WriteLine(mostVotes[1] + " | Votes: " + mostVotes.Last());
        Console.WriteLine();

        // Top Rated Restaurant
        var topRating = data
            .Where(x => double.TryParse(x[x.Length - 2], out _))
            .OrderByDescending(x => double.Parse(x[x.Length - 2]))
            .First();

        Console.WriteLine("Top Rated Restaurant:");
        Console.WriteLine(topRating[1] + " | Rating: " + topRating[topRating.Length - 2]);
        Console.WriteLine();

        // City with Most Restaurants
        var topCity = data
            .GroupBy(x => x[2])
            .OrderByDescending(g => g.Count())
            .First();

        Console.WriteLine("City with Most Restaurants:");
        Console.WriteLine(topCity.Key + " | Count: " + topCity.Count());
        Console.WriteLine();

        // Most Popular Cuisine
        var cuisineDict = new Dictionary<string, int>();

        foreach (var row in data)
        {
            var cuisines = row[3].Split(',');

            foreach (var c in cuisines)
            {
                var cuisine = c.Trim();

                if (!cuisineDict.ContainsKey(cuisine))
                    cuisineDict[cuisine] = 0;

                cuisineDict[cuisine]++;
            }
        }

        var topCuisine = cuisineDict
            .OrderByDescending(x => x.Value)
            .First();

        Console.WriteLine("Most Popular Cuisine:");
        Console.WriteLine(topCuisine.Key + " | Restaurants: " + topCuisine.Value);
        Console.WriteLine();

        // Average Rating
        var avgRating = data
            .Where(x => double.TryParse(x[x.Length - 2], out _))
            .Average(x => double.Parse(x[x.Length - 2]));

        Console.WriteLine("Average Rating: " + avgRating.ToString("0.00"));
        Console.WriteLine();

        // Restaurants with Online Delivery
        var onlineDelivery = data
            .Count(x => x.Length > 6 && x[6].Trim().ToLower() == "yes");

        Console.WriteLine("Restaurants with Online Delivery: " + onlineDelivery);
    }
}


// C:\Users\venka\source\repos\RestaurantAnalysis\RestaurantAnalysis
// python -m streamlit run dashboard.py