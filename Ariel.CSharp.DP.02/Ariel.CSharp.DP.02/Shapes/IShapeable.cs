namespace CSharpDP02.Shapes
{
    internal interface IShapeable
    {
        long GetArea();

        void Move(Point i_NewStartPoint);

        void Resize();

        bool IsInside(Shape i_Shape);
    }
}
