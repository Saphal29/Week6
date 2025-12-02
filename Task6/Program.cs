using System;
using System.Collections.Generic;
using System.Linq;

// Booking class
class TourBooking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}

// Projected class for the summary
class TourSummary
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public string Category { get; set; } 
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        List<TourBooking> tours = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Aarav", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
            new TourBooking { CustomerName = "Sita", Destination = "Bali", Price = 45000, DurationInDay = 5, IsInternational = true },
            new TourBooking { CustomerName = "Kamal", Destination = "Kathmandu", Price = 12000, DurationInDay = 4, IsInternational = false },
            new TourBooking { CustomerName = "Riya", Destination = "Thailand", Price = 38000, DurationInDay = 6, IsInternational = true },
            new TourBooking { CustomerName = "Binita", Destination = "Lumbini", Price = 15000, DurationInDay = 2, IsInternational = false }
        };

        
        var filtered = tours
            .Where(t => t.Price > 10000 || t.DurationInDay > 4);

      
        var summaryList = filtered
            .Select(t => new TourSummary
            {
                CustomerName = t.CustomerName,
                Destination = t.Destination,
                Price = t.Price,
                Category = t.IsInternational ? "International" : "Domestic"
            });

        
        var sorted = summaryList
            .OrderBy(t => t.Category)          
            .ThenBy(t => t.Price);

       
        Console.WriteLine("=== Tour Summary Report ===\n");

        foreach (var tour in sorted)
        {
            Console.WriteLine(
                $"Customer: {tour.CustomerName}\n" +
                $"Destination: {tour.Destination}\n" +
                $"Category: {tour.Category}\n" +
                $"Price: Rs. {tour.Price}\n" +
                $"----------------------------"
            );
        }
    }
}
