using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task1Cylinder : Task1Circle
    {
        private double height;
        public Task1Cylinder() { }
        public Task1Cylinder(double radius) : base (radius)
        {
        }
        public Task1Cylinder(double radius, string color, double h) : base(radius, color)
        {
            height = h;
        }
        public Task1Cylinder(double radius, double h) : base(radius)
        {
            height = h;
        }
        public double getHeight()
        {
            return height;
        }
        public void setHeight(double h)
        {
            height = h;
        }
        public double getVolumne()
        {
            return 3.14 * height * radius;
        }
        public string toString()
        {
            string s = base.toString();
            return $"Cylinder[{s}, Height{height}]";
        }
    }
}
