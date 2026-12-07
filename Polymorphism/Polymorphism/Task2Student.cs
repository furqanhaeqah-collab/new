using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Task2Student : Task2Person
    {
        private string program;
        private int year;
        private double fee;
        public Task2Student(string name, string address, string p, int y, double f) : base(name, address)
        {
            program = p;
            year = y;
            fee = f;
        }
        public string getProgram()
        {
            return program;
        }
        public void setProgram(string p) 
        {
            program = p;
        }
        public int getYear() 
        {
            return year;
        }
        public void setYear(int y)
        {
            year = y;
        }
        public double getFee()
        {
            return fee;
        }
        public void setFee(double f)
        {
            fee = f;
        }
        public string toString()
        {
            string s = base.toString();
            return $"Student[{s}, program = {program} ,year = {year} ,fee = {fee}]";
        }
    }
}
