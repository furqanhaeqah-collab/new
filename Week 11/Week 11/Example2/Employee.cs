using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example_2
{
    public abstract class Employee
    {
        public string Name;
        protected Employee(string name)
        {
            Name = name;
        }
        public abstract double MonthlyPay();
        public void PrintSlip() 
        {
            Console.WriteLine($"{Name}: Rs. {MonthlyPay()}");
        }
    }
}
