using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example1
{
    public class Rectangle : Shape
    {
        public readonly double Width;
        public readonly double Height;
        public Rectangle(double width, double height) : base("Rectangle")
        {
            Width = width;
            Height = height;
        }
        public override double Area()
        {
            return Width * Height;
        }
        public override string Describe() 
        {
            return base.Describe() + $" ({Width} x {Height})";
        }
    }
}
