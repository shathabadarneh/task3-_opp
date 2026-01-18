using System;

//  Interface
interface IShape
{
    double Area(); 
    double Size();
}

// Square
class Square : IShape
{
    public double side;

    public Square(double s)
    {
        side = s;
    }

    public double Area() => side * side;
    public double Size() => 4 * side;
}

// Circle
class Circle : IShape
{
    public double radius;

    public Circle(double r)
    {
        radius = r;
    }

    public double Area() => 3.14 * radius * radius;
    public double Size() => 2 * 3.14 * radius;
}

//  Rectangle 
class Rectangle : IShape
{
    public double width;
    public double height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public double Area() => width * height;
    public double Size() => 2 * (width + height);
}


class Program
{
    static void Main()
    {
        IShape[] shapes = {
            new Square(4),
            new Circle(3),
            new Rectangle(5, 2)
        };

        foreach (var shape in shapes)
        {
           
            Console.WriteLine($"Shape: {shape.GetType().Name}");
            Console.WriteLine($"- Area: {shape.Area()}");
            Console.WriteLine($"- Size: {shape.Size()}");
        }
    }
}