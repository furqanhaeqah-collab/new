using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task3Animal
    {
        protected string name;
        public Task3Animal(string n)
        {
            name = n;
        }
        public string toString()
        {
            return $"Animal[name = {name}]";
        }
    }
}
