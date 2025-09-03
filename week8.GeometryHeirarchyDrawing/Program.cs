using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week8.GeometryHeirarchyDrawing
{
    class Shape
    {
        public virtual double Area()
        {
            return 0;
        }
        public virtual double perimeter()
        {
            return 0;
        }
    }
    class Rectangle : Shape
    {
        public double width;
        public double height;
        public override double Area()
        {
            return width * height;
        }
        public override double perimeter()
        {
            return 2 * (width + height);
        }
        public void Draw()
        {
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
    class Circle : Shape
    {
        public double radius;
        public override double Area()
        {
            return Math.PI * radius * radius;
        }
        public override double perimeter()
        {
            return 2 * Math.PI * radius;
        }

        public void Draw()
        {
            double thickness = 0.4;
            double rIn = radius - thickness, rOut = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rOut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }
    class Triangle : Shape
    {
        public double sideA;
        public double sideB;
        public double sideC;
        public override double Area()
        {
            double s = (sideA + sideB + sideC) / 2;
            return Math.Sqrt(s * (s - sideA) * (s - sideB) * (s - sideC));
        }
        public override double perimeter()
        {
            return sideA + sideB + sideC;
        }
        public void draw()
        {
            int height = (int)Math.Round((2 * Area()) / sideA);
            for (int i = 1; i <= height; i++)
            {
                Console.Write(new string(' ', height - i));
                Console.WriteLine(new string('*', i * 2 - 1));
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Which shape do you want to calculate? (rectangle, circle, triangle)");
                string shapeType = Console.ReadLine().ToLower();
                switch (shapeType)
                {
                    case "rectangle":
                        Rectangle rect = new Rectangle();
                        Console.WriteLine("Enter width:");
                        rect.width = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Enter height:");
                        rect.height = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Area: {rect.Area()}");
                        Console.WriteLine($"Perimeter: {rect.perimeter()}");
                        rect.Draw();
                        break;
                    case "circle":
                        Circle circ = new Circle();
                        Console.WriteLine("Enter radius:");
                        circ.radius = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Area: {circ.Area()}");
                        Console.WriteLine($"Perimeter: {circ.perimeter()}");
                        circ.Draw();
                        break;
                    case "triangle":
                        Triangle tri = new Triangle();
                        Console.WriteLine("Enter side A:");
                        tri.sideA = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Enter side B:");
                        tri.sideB = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Enter side C:");
                        tri.sideC = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Area: {tri.Area()}");
                        Console.WriteLine($"Perimeter: {tri.perimeter()}");
                        tri.draw();
                        break;
                    default:
                        Console.WriteLine("Unknown shape type.");
                        break;
                }
                Console.WriteLine("Press any key to go again...");
                Console.ReadKey();
            }
        }
    }

}
