namespace Abs_class
{
    abstract class Shape
    {
        public abstract double GetPerimeter();
        public abstract double GetArea();
        public virtual string GetInfo() => "Hello";
    }

    class Rectangle : Shape
    {
        public int X { get; set; }
        public int Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }

        public override double GetArea() => Width * Height;
        public override double GetPerimeter() => (Width + Height) * 2;
        public override string GetInfo() => $"Rectangle: Width={Width}, Height={Height}";
    }

    class Circle : Shape
    {
        public double Radius { get; set; }

        public override double GetArea() => Radius * Radius * Math.PI;
        public override double GetPerimeter() => 2 * Math.PI * Radius;
        public override string GetInfo() => $"Circle: Radius={Radius}";
    }

    class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public override double GetPerimeter() => SideA + SideB + SideC;

        public override double GetArea()
        {
            double s = GetPerimeter() / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override string GetInfo() => $"Triangle: Sides={SideA}, {SideB}, {SideC}";
    }

    class Square : Shape
    {
        public double Side { get; set; }

        public override double GetPerimeter() => Side * 4;
        public override double GetArea() => Side * Side;
        public override string GetInfo() => $"Square: Side={Side}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[]
            {
            new Rectangle { Width = 5, Height = 3 },
            new Circle { Radius = 4 },
            new Triangle { SideA = 3, SideB = 4, SideC = 5 },
            new Square { Side = 6 }
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"{shape.GetInfo()}");
                Console.WriteLine($"Area: {shape.GetArea():F2}");
                Console.WriteLine($"Perimeter: {shape.GetPerimeter():F2}");
                Console.WriteLine();
            }
        }
    }
}
