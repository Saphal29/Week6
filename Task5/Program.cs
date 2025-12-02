using System;
using System.Collections.Generic;
using System.Linq;


class CashierSales
{
    public string CashierName { get; set; }
    public double Sales { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Music
{
    public string Title { get; set; }
    public int DurationSeconds { get; set; }
}

class Program
{
    static void Main()
    {
       

        List<CashierSales> sales = new List<CashierSales>
        {
            new CashierSales { CashierName = "Aashish", Sales = 4500 },
            new CashierSales { CashierName = "Bina", Sales = 5200 },
            new CashierSales { CashierName = "Kiran", Sales = 3900 },
            new CashierSales { CashierName = "Sita", Sales = 6100 }
        };

        int totalCashiers = sales.Count();
        double totalSales = sales.Sum(s => s.Sales);
        double highest = sales.Max(s => s.Sales);
        double lowest = sales.Min(s => s.Sales);
        double average = sales.Average(s => s.Sales);

        Console.WriteLine("=== Aggregation ===");
        Console.WriteLine($"Total Cashiers: {totalCashiers}");
        Console.WriteLine($"Total Sales: Rs. {totalSales}");
        Console.WriteLine($"Highest Sales: Rs. {highest}");
        Console.WriteLine($"Lowest Sales: Rs. {lowest}");
        Console.WriteLine($"Average Sales: Rs. {average}");

       

        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Ram", Age = 17 },
            new Applicant { Name = "Sita", Age = 19 },
            new Applicant { Name = "Hari", Age = 22 },
            new Applicant { Name = "Mina", Age = 18 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\n=== Quantifier Operators ===");
        Console.WriteLine($"Any applicant under 18? {anyUnder18}");
        Console.WriteLine($"All applicants above 16? {allAbove16}");

        

        List<Music> songs = new List<Music>
        {
            new Music { Title = "Song A", DurationSeconds = 180 },
            new Music { Title = "Song B", DurationSeconds = 240 },
            new Music { Title = "Song C", DurationSeconds = 300 },
            new Music { Title = "Song D", DurationSeconds = 130 },
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();

        var firstAbove4Min = songs.First(s => s.DurationSeconds > 240); // > 4 min

        var safe10Min = songs.FirstOrDefault(s => s.DurationSeconds > 600);
        // null if none found

        Console.WriteLine("\n=== Element Operators ===");
        Console.WriteLine($"First Song: {firstSong.Title}");
        Console.WriteLine($"Last Song: {lastSong.Title}");
        Console.WriteLine($"First song > 4 min: {firstAbove4Min.Title}");

        Console.WriteLine("First song > 10 min:");
        if (safe10Min == null)
            Console.WriteLine("None found");
        else
            Console.WriteLine(safe10Min.Title);
    }
}
