using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task2Staff : Task2Person
    {
        public string school;
        public double pay;
        public Task2Staff(string name, string address, string school, double pay) : base (name, address)
        {
            this.school = school;
            this.pay = pay;
        }
        public string getSchool()
        {
            return school;
        }
        public void setSchool(string s)
        {
            school = s;
        }
        public double getPay()
        {
            return pay;
        }
        public void setPay(double p)
        {
            pay = p;
        }
        public string toString()
        {
            string s = base.toString();
            return $"Staff[{s}, school = {school}, pay = {pay}]";
        }
    }
}
