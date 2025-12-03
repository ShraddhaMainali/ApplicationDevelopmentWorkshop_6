using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2;

// Delegate for calculate
public delegate int DelegateCalculate();

// Delegate for discount
public delegate double DelegateDiscountStrategy();

public class Calculate
{
    // These methods normally take parameters,
    // but here we follow your format (no parameters).
    public static int Add()
    {
        return 5;   
    }

    public static int Subtract()
    {
        return 3;  
    }

    public static void Main()
    {
        DelegateCalculate del1;
        del1 = Add;

        DelegateCalculate del2;
        del2 = Subtract;

        Console.WriteLine("Add Result = " + del1());
        Console.WriteLine("Subtract Result = " + del2());


        // Discount Section 

        Discount discountObj = new Discount();

        DelegateDiscountStrategy d1 = discountObj.FestivalDiscount;
        DelegateDiscountStrategy d2 = discountObj.SeasonalDiscount;
        DelegateDiscountStrategy d3 = discountObj.NoDiscount;

        Console.WriteLine("Festival Discount Price = " + d1());
        Console.WriteLine("Seasonal Discount Price = " + d2());
        Console.WriteLine("No Discount Price = " + d3());
    }
}

public class Discount
{
    // Using dummy price = 1000
    private double price = 1000;

    public double FestivalDiscount()
    {
        return price - (price * 0.20);
    }

    public double SeasonalDiscount()
    {
        return price - (price * 0.10);
    }

    public double NoDiscount()
    {
        return price;
    }
}
