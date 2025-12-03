using System;

namespace task_2;

class Program
{
    static void Main(string[] args)
    {
        Discounts dis = new Discounts();
        double original = 1000;

        // Calling with Festival Discount
        double festivalPrice = dis.CalculateFinalPrice(original, dis.FestivalDiscount);
        Console.WriteLine("Festival Discount Price = " + festivalPrice);

        // Calling with Seasonal Discount
        double seasonalPrice = dis.CalculateFinalPrice(original, dis.SeasonalDiscount);
        Console.WriteLine("Seasonal Discount Price = " + seasonalPrice);

        // Calling with No Discount
        double noDiscountPrice = dis.CalculateFinalPrice(original, dis.NoDiscount);
        Console.WriteLine("No Discount Price = " + noDiscountPrice);


        //30% DISCOUNT USING LAMBDA 
        double lambdaPrice = dis.CalculateFinalPrice(original, p => p - (p * 0.30));
        Console.WriteLine("Lambda Discount (30%) Price = " + lambdaPrice);
    }
}
