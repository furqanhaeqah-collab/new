using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example1
{
    public abstract class Shape
    {
        public string Name;
        protected Shape(string name)
        {
            Name = name;
        }
        public virtual string Describe()
        {
            return $"{Name} with area {Area():F2}";
        }
        public abstract double Area();
    }
}
