using System;
using System.Linq;
using System.Collections.Generic;

// Book class
class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

// Student class
class Student
{
    public string Name { get; set; }
}

class Program
{
    static void Main()
    {
        

        List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
        var squared = nums.Select(n => n * n);

        Console.WriteLine("Squared Numbers:");
        foreach (var x in squared)
            Console.WriteLine(x);

       

        List<Book> books = new List<Book>
        {
            new Book { Title = "DSA Mastery", Price = 800 },
            new Book { Title = "C# Pro Guide", Price = 1500 },
            new Book { Title = "AI Basics", Price = 1200 },
            new Book { Title = "Math for CS", Price = 950 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("\nPremium Books (Price > 1000):");
        foreach (var b in premiumBooks)
            Console.WriteLine($"{b.Title} - Rs. {b.Price}");

        

        List<Student> students = new List<Student>
        {
            new Student { Name = "Krish" },
            new Student { Name = "Aasaphal" },
            new Student { Name = "Buddha" },
            new Student { Name = "Ram" },
            new Student { Name = "Laxmi" },
            new Student { Name = "Reema" },
            new Student { Name = "Shreya" },
            new Student { Name = "Anish" },
            new Student { Name = "Aakash" },
            new Student { Name = "Kabita" }
        };

        var sortedStudents = students.OrderBy(s => s.Name);

        Console.WriteLine("\nSorted Student Names:");
        foreach (var s in sortedStudents)
            Console.WriteLine(s.Name);
    }
}
