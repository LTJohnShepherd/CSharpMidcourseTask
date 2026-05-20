using System;

namespace CSharpDP02.Shapes
{
/*
    public class Point : Shape
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(String i_ShapesName, int i_X, int i_Y)
            : base(i_ShapesName)
        {
            this.X = i_X;
            this.Y = i_Y;
        }

        public override void Move(Point i_NewStartPoint)
        {
            this.X = i_NewStartPoint.X;
            this.Y = i_NewStartPoint.Y;
        }

        public override void Resize()
        {
            Console.WriteLine("Can not resize Point");
        }

        public override bool IsInside(Shape i_Shape)
        {
            try
            {
                //Casting
                Point point = (Point)i_Shape;
                if (this.X == point.X && this.Y == point.Y)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine("Shape Probably is not a Point");
            }
            return false;
        }

        public override String ToString()
        {
            return $"Hello, I'm a Point with X - value of : {this.X} and Y - value of : {this.Y}";
        }

    }
    */

        
    public class Point : Shape
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(string i_ShapesName, int i_X, int i_Y)
            : base(i_ShapesName)
        {
            this.X = i_X;
            this.Y = i_Y;
        }

        public override long GetArea()
        {
            return 0;
        }

        public override void Move(Point i_NewStartPoint)
        {
            this.X = i_NewStartPoint.X;
            this.Y = i_NewStartPoint.Y;
        }

        public override void Resize()
        {
            Console.WriteLine("Can not resize Point");
        }

        public override bool IsInside(Shape i_Shape)
        {
            try
            {
                //Casting
                Point point = (Point)i_Shape;
                if (this.X == point.X && this.Y == point.Y)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine("Shape Probably is not a Point");
            }
            return false;
        }

        public override string ToString()
        {
            return $"Hello, I'm a Point with X - value of : {this.X} and Y - value of : {this.Y}";
        }

    }
}
