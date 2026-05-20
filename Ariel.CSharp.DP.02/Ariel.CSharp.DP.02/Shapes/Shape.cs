namespace CSharpDP02.Shapes
{
    /*public abstract class Shape
    {
        public String Name { get; set; }

        public Shape(String i_ShapesName)
        {
            Name = i_ShapesName;
        }

        public virtual long GetArea() { return 0; }

        public abstract void Move(Point i_NewStartPoint);

        public abstract void Resize();

        public abstract bool IsInside(Shape i_Shape);

        public abstract override string ToString();
    }*/

    public abstract class Shape : IShape ,IShapeable
    {
        public string Name { get; set; }

        protected Shape(string i_ShapesName)
        {
            Name = i_ShapesName;
        }

        public virtual long GetArea() { return 0; }
         
        public abstract void Move(Point i_NewStartPoint);
        
        public abstract void Resize();
        
        public abstract bool IsInside(Shape i_Shape);
        
        public abstract override string ToString();
    }
}
