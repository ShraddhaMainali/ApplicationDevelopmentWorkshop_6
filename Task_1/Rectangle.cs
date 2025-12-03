public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get => length; 
        set => length = value;
    }

    public double Breadth
    {
        get => breadth; 
        set => breadth = value;
    }

    public double GetArea() => Length * Breadth;
    public string showDetails() => $"Length: {Length}, Breadth: {Breadth}, Area: {GetArea()}";
    public double GetPerimeter() => 2 * (Length + Breadth);


    public static void Main(string[] args)
    {
        Rectangle rect = new Rectangle();
        rect.Length = 5.0;
        rect.Breadth = 3.0;
        System.Console.WriteLine(rect.showDetails());
        System.Console.WriteLine($"Perimeter: {rect.GetPerimeter()}");
    }
}






