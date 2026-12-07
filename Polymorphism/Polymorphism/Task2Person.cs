using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task2Person
    {
        protected string name;
        protected string address;
        public Task2Person(string n, string add) 
        {
            name = n;
            address = add;
        }
        public string getName()
        {
            return name;
        }
        public string getAddress() 
        {
            return address;
        }
        public void setAddress(string add)
        {
            address = add;
        }
        public string toString()
        {
            return $"Person[name = {name}, address = {address}]";
        }
    }
}
