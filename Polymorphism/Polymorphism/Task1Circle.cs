using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task1Circle
    {
        protected double radius;
        protected string color;
        public Task1Circle() { }
        public Task1Circle(double r)
        {
            radius = r;
        }
        public Task1Circle(double r, string c)
        {
            radius = r;
            color = c;
        }
        public double getRadius()
        {
            return radius;
        }
        public void setRadius(double r)
        {
            radius = r;
        }
        public string getColor()
        {
            return color;
        }
        public void setColor(string c) 
        {
            color = c;
        }
        public double getArea()
        {
            return 3.14 * radius;
        }
        public string toString()
        {
            return $"radius = {radius.ToString()}, color = {color}";
        } 
    }
}
