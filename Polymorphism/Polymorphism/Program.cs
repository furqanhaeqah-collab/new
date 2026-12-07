using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Program
    {
        static void Main(string[] args)
        {
            //------------Task 1-------------------
            Task1Cylinder c1 = new Task1Cylinder();
            c1.setRadius(10);
            c1.setHeight(100);
            c1.setColor("red");
            double r = 25.4;
            double h = 39.7;
            string c = "white";
            Task1Cylinder c2 = new Task1Cylinder(r,c,h);
            double radius = 12;
            double height = 58.9;
            Task1Cylinder c3 = new Task1Cylinder(radius,height);
            c3.setColor("black");
            Console.WriteLine(c1.toString());
            Console.WriteLine(c2.toString());
            Console.WriteLine(c3.toString());
            double v = c3.getVolumne();
            Console.WriteLine(v);

            //---------------Task 2------------------
            string name = "Sadaf";
            string address = "Sahiwal";
            string school = "Pata nhi";
            double pay = 100000;
            Task2Staff staff = new Task2Staff(name,address,school,pay);
            Console.WriteLine(staff.toString());
            string n = "Sadaf";
            string add = "Sahiwal";
            string p = "Pata nhi";
            int y = 2007;
            double f= 100000;
            Task2Student student = new Task2Student(n, add, p, y,f);
            Console.WriteLine(student.toString());

            //---------------Task 3------------------

        }
    }
}
