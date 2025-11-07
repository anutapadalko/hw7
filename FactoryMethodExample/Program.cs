using System;
using System.Text;

namespace FactoryMethodExample
{
    interface IFigure
    {
        void GetInfo();
    }
    class Circle : IFigure
    {
        private int radius;
        public Circle(int radius) { this.radius = radius; }
        public void GetInfo() => Console.WriteLine($"Circle with radius {radius}");
    }

    class Rectangle : IFigure
    {
        private int width;
        private int height;
        public Rectangle(int width, int height) { this.width = width; this.height = height; }
        public void GetInfo() => Console.WriteLine($"Rectangle width {width} height {height}");
    }
    abstract class FigureCreator
    {
        public abstract IFigure CreateFigure();
    }
    class CircleCreator : FigureCreator
    {
        private int radius;
        public CircleCreator(int radius) { this.radius = radius; }
        public override IFigure CreateFigure() => new Circle(radius);
    }

    class RectangleCreator : FigureCreator
    {
        private int width;
        private int height;
        public RectangleCreator(int w, int h) { width = w; height = h; }
        public override IFigure CreateFigure() => new Rectangle(width, height);
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            FigureCreator circleCreator = new CircleCreator(7);
            IFigure circle = circleCreator.CreateFigure();
            circle.GetInfo();

            FigureCreator rectCreator = new RectangleCreator(10, 5);
            IFigure rectangle = rectCreator.CreateFigure();
            rectangle.GetInfo();

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
