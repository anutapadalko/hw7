using System;

namespace DecoratorChristmasTree
{
    abstract class ChristmasTree
    {
        public abstract string GetDescription();
        public abstract double GetCost();
        public abstract void Light();
    }

    class BasicChristmasTree : ChristmasTree
    {
        public override string GetDescription()
        {
            return "Basic Christmas Tree";
        }

        public override double GetCost()
        {
            return 500.0; 
        }

        public override void Light()
        {
            Console.WriteLine("Tree is standing without lights");
        }
    }

    abstract class TreeDecorator : ChristmasTree
    {
        protected ChristmasTree tree;

        public TreeDecorator(ChristmasTree tree)
        {
            this.tree = tree;
        }

        public override string GetDescription()
        {
            return tree.GetDescription();
        }

        public override double GetCost()
        {
            return tree.GetCost();
        }

        public override void Light()
        {
            tree.Light();
        }
    }

    class BallsDecorator : TreeDecorator
    {
        public BallsDecorator(ChristmasTree tree) : base(tree)
        {
        }

        public override string GetDescription()
        {
            return tree.GetDescription() + ", balls";
        }

        public override double GetCost()
        {
            return tree.GetCost() + 50.0; 
        }
    }

    class StarDecorator : TreeDecorator
    {
        public StarDecorator(ChristmasTree tree) : base(tree)
        {
        }

        public override string GetDescription()
        {
            return tree.GetDescription() + ", star on top";
        }

        public override double GetCost()
        {
            return tree.GetCost() + 100.0; 
        }
    }

    class GarlandDecorator : TreeDecorator
    {
        private string color;

        public GarlandDecorator(ChristmasTree tree, string color) : base(tree)
        {
            this.color = color;
        }

        public override string GetDescription()
        {
            return tree.GetDescription() + ", garland (" + color + ")";
        }

        public override double GetCost()
        {
            return tree.GetCost() + 150.0; 
        }

        public override void Light()
        {
            tree.Light();
            Console.WriteLine("Garland is shining with " + color + " color!");
        }
    }

    class ToysDecorator : TreeDecorator
    {
        public ToysDecorator(ChristmasTree tree) : base(tree)
        {
        }

        public override string GetDescription()
        {
            return tree.GetDescription() + ", colorful toys";
        }

        public override double GetCost()
        {
            return tree.GetCost() + 75.0; 
        }
    }

    class TinselDecorator : TreeDecorator
    {
        public TinselDecorator(ChristmasTree tree) : base(tree)
        {
        }

        public override string GetDescription()
        {
            return tree.GetDescription() + ", tinsel";
        }

        public override double GetCost()
        {
            return tree.GetCost() + 30.0; 
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Example 1: Simple Tree");
            ChristmasTree tree1 = new BasicChristmasTree();
            Console.WriteLine($"Description: {tree1.GetDescription()}");
            Console.WriteLine($"Cost: ${tree1.GetCost()}");
            tree1.Light();
            Console.WriteLine();

            Console.WriteLine("Example 2: Tree with Decorations");
            ChristmasTree tree2 = new BasicChristmasTree();
            tree2 = new BallsDecorator(tree2);
            tree2 = new StarDecorator(tree2);
            Console.WriteLine($"Description: {tree2.GetDescription()}");
            Console.WriteLine($"Cost: ${tree2.GetCost()}");
            tree2.Light();
            Console.WriteLine();

            Console.WriteLine("Example 3: Fully Decorated Tree");
            ChristmasTree tree3 = new BasicChristmasTree();
            tree3 = new BallsDecorator(tree3);
            tree3 = new StarDecorator(tree3);
            tree3 = new ToysDecorator(tree3);
            tree3 = new TinselDecorator(tree3);
            tree3 = new GarlandDecorator(tree3, "multicolor");
            Console.WriteLine($"Description: {tree3.GetDescription()}");
            Console.WriteLine($"Cost: ${tree3.GetCost()}");
            tree3.Light();
            Console.WriteLine();

            Console.WriteLine("Example 4: Tree with Multiple Garlands");
            ChristmasTree tree4 = new BasicChristmasTree();
            tree4 = new GarlandDecorator(tree4, "red");
            tree4 = new GarlandDecorator(tree4, "blue");
            tree4 = new GarlandDecorator(tree4, "green");
            Console.WriteLine($"Description: {tree4.GetDescription()}");
            Console.WriteLine($"Cost: ${tree4.GetCost()}");
            tree4.Light();

            Console.ReadKey();
        }
    }
}