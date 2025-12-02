using System;

public delegate double DiscountStrategy(double price);

class Shop
{
    public static double FestivalDiscount(double price) => price * 0.80;   
    public static double SeasonalDiscount(double price) => price * 0.90;   
    public static double NoDiscount(double price) => price;                
}

class Program
{
    
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }

    static void Main()
    {
        double price = 1000;

       
        Console.WriteLine("Festival Discount: " +
            CalculateFinalPrice(price, Shop.FestivalDiscount));

        Console.WriteLine("Seasonal Discount: " +
            CalculateFinalPrice(price, Shop.SeasonalDiscount));

        Console.WriteLine("No Discount: " +
            CalculateFinalPrice(price, Shop.NoDiscount));

        
        Console.WriteLine("Lambda 30% Discount: " +
            CalculateFinalPrice(price, p => p * 0.70));
    }
}
