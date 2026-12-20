using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example_2
{
    public class PermanentEmployee : Employee
    {
        private readonly double salary;
        public PermanentEmployee(string name, double salary) : base(name)
        {
            this.salary = salary;
        }
        public override double MonthlyPay()
        {
            return salary;
        }
    }
}
