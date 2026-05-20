using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDP02.Shapes
{
    public class Rectangle : Shape
    {
        private Point TopLeft { get; set; }
        private Point BottomRight { get; set; }

        public Rectangle(string i_ShapesName, Point i_TopLeft, Point i_BottomRight)
            : base(i_ShapesName)
        {
            this.TopLeft = i_TopLeft;
            this.BottomRight = i_BottomRight;
        }

        public override void Move(Point i_NewStartPoint)
        {
            int deltaX = i_NewStartPoint.X - this.TopLeft.X;
            int deltaY = i_NewStartPoint.Y - this.TopLeft.Y;

            Point newBottomRight = new Point(
                this.BottomRight.Name,
                this.BottomRight.X + deltaX,
                this.BottomRight.Y + deltaY);

            this.BottomRight.Move(newBottomRight);
            this.TopLeft.Move(i_NewStartPoint);
        }

        public override void Resize()
        {
            int width = this.BottomRight.X - this.TopLeft.X;
            int height = this.BottomRight.Y - this.TopLeft.Y;

            Point newBottomRight = new Point(
                this.BottomRight.Name,
                this.BottomRight.X + width,
                this.BottomRight.Y + height);

            this.BottomRight.Move(newBottomRight);
        }

        public override bool IsInside(Shape i_Shape)
        {
            try
            {
                Point point = (Point)i_Shape;

                if (point.X >= this.TopLeft.X &&
                    point.X <= this.BottomRight.X &&
                    point.Y >= this.TopLeft.Y &&
                    point.Y <= this.BottomRight.Y)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Shape Probably is not a Point");
            }

            return false;
        }

        public override long GetArea()
        {
            int width = this.BottomRight.X - this.TopLeft.X;
            int height = this.BottomRight.Y - this.TopLeft.Y;

            return width * height;
        }

        public override string ToString()
        {
            return $"Hello, I'm a Rectangle with TopLeft point ({this.TopLeft.X},{this.TopLeft.Y}) and BottomRight point ({this.BottomRight.X},{this.BottomRight.Y})";
        }
    }
}
