using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task3Mammal : Task3Animal
    {
        public Task3Mammal(string name) : base(name)
        {
        }
        public string toString()
        {
            string s = base.toString();
            return $"Mammal[{s}]";
        }
    }
}
