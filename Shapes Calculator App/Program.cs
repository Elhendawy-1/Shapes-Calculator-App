namespace Shapes_Calculator_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Shapes Calculator App!");
            List<Shape> Shapes = new List<Shape>();
            bool KeepRunning = true;

            while (KeepRunning)
            {
                Console.WriteLine("\n\nPlease select a shape to calculate:");
                Console.WriteLine("1. Circle");
                Console.WriteLine("2. Rectangle");
                Console.WriteLine("3. Triangle");
                Console.WriteLine("4. View all shapes details");
                Console.WriteLine("5. Exit");
                Console.WriteLine("------------------------------");

                string Choose = Console.ReadLine();
                switch (Choose)
                {
                    case "1":
                        Shapes.Add(CreateCircle());
                        break;
                    case "2":
                        Shapes.Add(CreateRectangle());
                        break;
                    case "3":
                        Shapes.Add(CreateTriangle());
                        break;
                    case "4":
                        DisplayShapes(Shapes);
                        break;
                    case "5":
                        KeepRunning = false;
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please select a valid option.");
                        break;
                }

            }
        }

        static double GetValidDouble()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double Value) && Value > 0)
                    return Value;
                else
                    Console.Write("Invalid input. Please enter a valid positive number: ");
            }
        }

        abstract class Shape
        {
            public abstract double CalculateArea();
            public abstract double CalculatePerimeter();
        }

        class Circle : Shape
        {
            public double Radius { get; set; }
            public Circle(double Radius)
            {
                this.Radius = Radius;
            }

            public override double CalculateArea() => Math.PI * Radius * Radius;
            public override double CalculatePerimeter() => 2 * Math.PI * Radius;
        }

        class Rectangle : Shape
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public Rectangle(double Length, double Width)
            {
                this.Length = Length;
                this.Width = Width;
            }

            public override double CalculateArea() => Length * Width;
            public override double CalculatePerimeter() => 2 * (Length + Width);
        }

        class Triangle : Shape
        {
            public double SideA { get; set; }
            public double SideB { get; set; }
            public double SideC { get; set; }

            public Triangle(double SideA, double SideB, double SideC)
            {
                this.SideA = SideA;
                this.SideB = SideB;
                this.SideC = SideC;
            }

            public override double CalculateArea()
            {
                double S = (SideA + SideB + SideC) / 2;
                return Math.Sqrt(S * (S - SideA) * (S - SideB) * (S - SideC));
            }

            public override double CalculatePerimeter() => SideA + SideB + SideC;
        }

        static Circle CreateCircle()
        {
            Console.Write("\nEnter the radius of the circle: ");
            double radius = GetValidDouble();
            var circle = new Circle(radius);
            Console.WriteLine($"Circle created with radius {radius}");
            return circle;
        }

        static Rectangle CreateRectangle()
        {
            Console.Write("\nEnter the length of the rectangle: ");
            double length = GetValidDouble();
            Console.Write("Enter the width of the rectangle: ");
            double width = GetValidDouble();
            var Rectangle = new Rectangle(length, width);
            Console.WriteLine($"Rectangle created with length {length} and width {width}");
            return Rectangle;
        }

        static Triangle CreateTriangle()
        {
            Console.WriteLine("\nEnter the lengths of the three sides of the triangle:");
            Console.Write("Side A: ");
            double sideA = GetValidDouble();
            Console.Write("Side B: ");
            double sideB = GetValidDouble();
            Console.Write("Side C: ");
            double sideC = GetValidDouble();
            var triangle = new Triangle(sideA, sideB, sideC);
            Console.WriteLine($"Triangle created with sides {sideA}, {sideB}, and {sideC}");
            return triangle;
        }

        static void DisplayShapes(List<Shape> shapes)
        {
            if (shapes.Count == 0)
            {
                Console.WriteLine("\nNo shapes have been created yet.");
                return;
            }

            Console.WriteLine("\nShape Details:");
            foreach (var shape in shapes)
            {
                Console.WriteLine($"Type: {shape.GetType().Name}");
                Console.WriteLine($"Area: {shape.CalculateArea():F2}");
                Console.WriteLine($"Perimeter: {shape.CalculatePerimeter():F2}\n");
            }
        }

    }
}
