using System;

public delegate int Calculate(int a, int b);

class Program
{
    public static int Add(int x, int y) => x + y;
    public static int Subtract(int x, int y) => x - y;

    static void Main()
    {
        
        Console.WriteLine(" Task 1: Calculate Delegate");

        Calculate calc;

        calc = Add;
        Console.WriteLine("Addition: " + calc(10, 5));

        calc = Subtract;
        Console.WriteLine("Subtraction: " + calc(10, 5));

      
        Console.WriteLine("\n Task 2: Discount Delegate ");

        DiscountStrategy discount;

        discount = DiscountMethods.FestivalDiscount;
        Console.WriteLine("Festival Price: " + discount(1000));

        discount = DiscountMethods.SeasonalDiscount;
        Console.WriteLine("Seasonal Price: " + discount(1000));

        discount = DiscountMethods.NoDiscount;
        Console.WriteLine("No Discount Price: " + discount(1000));
    }
}