using System;

namespace CSharpDP02.Shapes
{
    /*public class Line : Shape
    {
        private Point StartPoint { get; set; }
        private Point EndPoint { get; set; }

        public Line(String i_ShapesName, Point i_StartPoint, Point i_EndPoint)
            : base(i_ShapesName)
        {
            this.StartPoint = i_StartPoint;
            this.EndPoint = i_EndPoint;
        }

        public override void Move(Point i_NewStartPoint)
        {
            Point newEndPoint = new Point(
                this.EndPoint.Name,
                this.EndPoint.X + i_NewStartPoint.X - this.StartPoint.X,
                this.EndPoint.Y + i_NewStartPoint.Y - this.StartPoint.Y);
            this.EndPoint.Move(newEndPoint);
            this.StartPoint.Move(i_NewStartPoint);
        }

        public override void Resize()
        {
            // Add you implementation here
        }

        public override bool IsInside(Shape i_Shape)
        {
            try
            {
                //Casting
                Line line = (Line)i_Shape;
                if (this.StartPoint.X == line.StartPoint.X && this.StartPoint.Y == line.StartPoint.Y
                    && this.EndPoint.X == line.EndPoint.X && this.EndPoint.Y == line.EndPoint.Y )
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine("Shape Probably is not a Point");
            }
            try
            {
                //Casting
                Point point = (Point)i_Shape;
                // y = mx + c
                // m = y2 - y1/ x2 - x1
                int m = (this.EndPoint.Y - this.StartPoint.Y) / (this.EndPoint.X - this.StartPoint.Y);

                // Y = StartPoint.Y, X = StartPoint.X, m = m => c? 
                // y = mx + c
                int c = StartPoint.Y - m * StartPoint.X;

                // m = m , c = c
                // y = mx + c
                if ((point.Y == (m * point.X) + c) && ((point.X >= StartPoint.X || point.Y >= StartPoint.Y) && (point.X <= EndPoint.X || point.Y <= EndPoint.Y)))
                        return true;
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
            return $"Hello, I'm a Line with start point with value of : ({this.StartPoint.X},{this.StartPoint.Y}) and End point with value of : ({this.EndPoint.X},{this.EndPoint.Y})";
        }

    }*/
    public class Line : Shape
    {
        private Point StartPoint { get; set; }
        private Point EndPoint { get; set; }

        public Line(string i_ShapesName, Point i_StartPoint, Point i_EndPoint)
            : base(i_ShapesName)
        {
            this.StartPoint = i_StartPoint;
            this.EndPoint = i_EndPoint;
        }

        public override void Move(Point i_NewStartPoint)
        {
            Point newEndPoint = new Point(
                this.EndPoint.Name,
                this.EndPoint.X + i_NewStartPoint.X - this.StartPoint.X,
                this.EndPoint.Y + i_NewStartPoint.Y - this.StartPoint.Y);
            this.EndPoint.Move(newEndPoint);
            this.StartPoint.Move(i_NewStartPoint);
        }

        public override void Resize()
        {
            int deltaX = this.EndPoint.X - this.StartPoint.X;
            int deltaY = this.EndPoint.Y - this.StartPoint.Y;

            Point newEndPoint = new Point(
                this.EndPoint.Name,
                this.EndPoint.X + deltaX,
                this.EndPoint.Y + deltaY);

            this.EndPoint.Move(newEndPoint);
        }

        public override bool IsInside(Shape i_Shape)
        {
            try
            {
                //Casting
                Line line = (Line)i_Shape;
                if (this.StartPoint.X == line.StartPoint.X && this.StartPoint.Y == line.StartPoint.Y && this.EndPoint.X == line.EndPoint.X && this.EndPoint.Y == line.EndPoint.Y)
                    return true;
            }
            catch (Exception e)
            {
                //Console.WriteLine(e);
                Console.WriteLine("Shape Probably is not a Line");
            }
            try
            {
                //Casting
                Point point = (Point)i_Shape;
                // y = mx + c
                // m = y2 - y1/ x2 - x1
                int m = (this.EndPoint.Y - this.StartPoint.Y) / (this.EndPoint.X - this.StartPoint.X);

                // Y = StartPoint.Y, X = StartPoint.X, m = m => c? 
                // y = mx + c
                int c = StartPoint.Y - m * StartPoint.X;

                // m = m , c = c
                // y = mx + c
                if ((point.Y == (m * point.X) + c) && ((point.X >= StartPoint.X || point.Y >= StartPoint.Y) && (point.X <= EndPoint.X || point.Y <= EndPoint.Y)))
                    return true;
            }
            catch (Exception e)
            {
                //Console.WriteLine(e);
                Console.WriteLine("Shape Probably is not a Point");
            }
            return false;
        }

        public override string ToString()
        {
            return $"Hello, I'm a Line with start point with value of : ({this.StartPoint.X},{this.StartPoint.Y}) and End point with value of : ({this.EndPoint.X},{this.EndPoint.Y})";
        }

        public override long GetArea()
        {
            return 0;
        }
    }
}
