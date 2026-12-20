using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example_2
{
    public class VisitingEmployee : Employee
    {
        private readonly int hours;
        private readonly decimal ratePerHour;
        public VisitingEmployee(string name, int hours, decimal ratePerHour) : base(name)
        {
            this.hours = hours;
            this.ratePerHour = ratePerHour;
            Console.WriteLine("Visiting Employee constructor");
        }
        public override double MonthlyPay() 
        {
            return (double)(hours * ratePerHour);
        }
    }
}
