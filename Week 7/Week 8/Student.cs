using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Week_8
{
    public class Student : Person
    {
        public string program;
        public int year;
        public double fee;
        public Student(string name, string address, string program, int year, double fee) : base(name, address)
        {
            this.program = program;
            this.year = year;
            this.fee = fee;
        }
        public void setProgram(string program)
        {
            this.program = program;
        }
        public string getProgram()
        {
            return program;
        }
        public void setYear(int year)
        {
            this.year = year;
        }
        public string getYear()
        {
            return year.ToString();
        }
        public void setFee(double fee)
        {
            this.fee = fee;
        }
        public string getFee()
        {
            return fee.ToString();
        }
        public override string ToString()
        {
            return base.ToString() + program + year + fee;
        }
    }
}
