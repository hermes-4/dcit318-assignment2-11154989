using System;
abstract class Shape
{
    public abstract double GetArea();
}


class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }
    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    private double width;
    private double height;
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

class Program
{
    static void Main(string[] args)
    {
        double radius = 10.0;
        double height = 5.0;
        double width = 6.0;

        Shape circle = new Circle(radius);
        Shape rectangle = new Rectangle(width, height);
        Console.WriteLine($"Area of circle with radius {radius}: {Math.Round(circle.GetArea(), 4)}");
        Console.WriteLine($"Area of rectangle with width {width} and height {height} is : {Math.Round(rectangle.GetArea(), 4)}");
    }
}