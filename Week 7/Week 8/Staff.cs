using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_8
{
    public class Staff : Person
    {
        public string school;
        public double pay;
        public Staff(string name, string address, string school, double pay) : base(name, address)
        {
            this.school = school;
            this.pay = pay;
        }
        public void setSchool(string school)
        {
            this.school = school;
        }
        public string getSchool()
        {
            return school;
        }
        public void setPay(double pay)
        {
            this.pay = pay;
        }
        public string getPay()
        {
            return pay.ToString();
        }
        public override string ToString()
        {
            return base.ToString() + school + pay;
        }
    }
}
