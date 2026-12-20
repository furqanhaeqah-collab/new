using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example1
{
    public class Circle : Shape
    {
        public readonly double Radius;
        public Circle(double radius) : base("Circle")
        {
            Radius = radius;
        }
        public override double Area()
        {
            return Math.PI* Radius * Radius;
        }
    }
}
