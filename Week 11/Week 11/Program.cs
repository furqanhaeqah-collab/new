using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Week_11.Example_2;
using Week_11.Example1;
using Week_11.Example3;
using Week_11.Example4;

namespace Week_11
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Example 1
            Shape[] shapes = { new Circle(2), new Rectangle(3, 4) };
            foreach (Shape s in shapes) 
            {
                Console.WriteLine(s.Describe());
            }
            // Example 2
            Employee e1 = new PermanentEmployee("Ayesha", 150000);
            Employee e2 = new VisitingEmployee("Bilal", 24, 2500);
            e1.PrintSlip();
            e2.PrintSlip();
            // Example 3
            IPrinter p1 = new OfficePrinter();
            IPrinter p2 = new MultiFunctionDevice();
            IScanner sc = new MultiFunctionDevice();
            p1.Print("Lab Manual");
            p2.Print("Attendance Sheet");
            Console.WriteLine(sc.Scan());
            Console.WriteLine(p1 is IScanner);
            Console.WriteLine(p2 is IScanner);
            // Example 4
            ILogger a = new ConsoleLogger();
            a.Log("Server started");
            a.LogError("Disk full");
            ILogger b = new FancyLogger();
            b.LogError("Disk full");
            ConsoleLogger c = new ConsoleLogger();
            c.LogError("Network down");
            ((ILogger)c).LogError("Network down");
            // Example 5
            
        }
    }
}
