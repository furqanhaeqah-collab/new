using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mids_Prep
{
    public class Week_3_below
    {
        private string name;
        private string description;
        public Week_3_below(string n, string d)
        {
            name = n;
            description = d;
        }
        public void setName(string n)
        {
            name = n;
        }
        public void getName()
        {
            Console.WriteLine("Name: " + name);
        }
        public void getDescription()
        {
            Console.WriteLine("Description: " + description);
        }
        public void setDescription(string d)
        {
            description = d;
        }
        public void setAll(string n, string d)
        {
            name = n;
            description = d;
        }
        public void display()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Description: " + description);
        }
    }
}