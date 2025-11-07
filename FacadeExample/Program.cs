using System;
using System.Text;

namespace FacadeExample
{
    class CircleSubsystem
    {
        private int radius;
        public CircleSubsystem(int radius) { this.radius = radius; }
        public void Draw() => Console.WriteLine($"Drawing circle with radius {radius}");
    }

    class RectangleSubsystem
    {
        private int width;
        private int height;
        public RectangleSubsystem(int w, int h) { width = w; height = h; }
        public void Draw() => Console.WriteLine($"Drawing rectangle {width}x{height}");
    }

    class TriangleSubsystem
    {
        private int a, b, c;
        public TriangleSubsystem(int a, int b, int c) { this.a = a; this.b = b; this.c = c; }
        public void Draw() => Console.WriteLine($"Drawing triangle sides {a}, {b}, {c}");
    }

    class ShapeFacade
    {
        public void DrawCircle(int radius)
        {
            var circle = new CircleSubsystem(radius);
            circle.Draw();
        }

        public void DrawRectangle(int width, int height)
        {
            var rect = new RectangleSubsystem(width, height);
            rect.Draw();
        }

        public void DrawTriangle(int a, int b, int c)
        {
            var tri = new TriangleSubsystem(a, b, c);
            tri.Draw();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var facade = new ShapeFacade();

            facade.DrawCircle(5);
            facade.DrawRectangle(8, 3);
            facade.DrawTriangle(3, 4, 5);

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
