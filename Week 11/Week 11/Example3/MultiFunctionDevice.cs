using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example3
{
    public class MultiFunctionDevice : IPrinter, IScanner
    {
        public void Print(string document)
        { 
            Console.WriteLine($"[MFD] Printing: {document}"); 
        }
        public string Scan()
        {
            return "Scanned page 1";
        }
    }
}
