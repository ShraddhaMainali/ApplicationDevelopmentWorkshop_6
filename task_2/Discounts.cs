using System;

namespace task_2;

public delegate double DiscountStrategy(double price);

public class Discounts
{
    // 20% off
    public double FestivalDiscount(double price)
    {
        return price - (price * 0.20);
    }

    // 10% off
    public double SeasonalDiscount(double price)
    {
        return price - (price * 0.10);
    }

    // 0% off
    public double NoDiscount(double price)
    {
        return price;
    }

    //Calculating final price using a delegate
    public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }
}
