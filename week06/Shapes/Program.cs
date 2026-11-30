using System;
using System.Collections.Generic;

namespace Shapes;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("Red", 4f);
        Console.WriteLine($"Square - Color: {square.GetColor()}, Area: {square.GetArea():F2}");

        Rectangle rectangle = new Rectangle("Blue", 5f, 3f);
        Console.WriteLine($"Rectangle - Color: {rectangle.GetColor()}, Area: {rectangle.GetArea():F2}");

        Circle circle = new Circle("Green", 2.5f);
        Console.WriteLine($"Circle - Color: {circle.GetColor()}, Area: {circle.GetArea():F2}");

        Console.WriteLine("\n--- Shapes List ---");

        List<Shape> shapes = new List<Shape>
        {
            square,
            rectangle,
            circle
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()}, Area: {shape.GetArea():F2}");
        }
    }
}