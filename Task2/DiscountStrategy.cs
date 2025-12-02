using System;

// Task 2 Delegate 
public delegate double DiscountStrategy(double price);

class DiscountMethods
{
    public static double FestivalDiscount(double price) => price * 0.80;
    public static double SeasonalDiscount(double price) => price * 0.90;
    public static double NoDiscount(double price) => price;
}