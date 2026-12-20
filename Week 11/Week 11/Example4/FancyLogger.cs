using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11.Example4
{
    public class FancyLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($">> {message}");
        }
        public void LogError(string message)
        {
            Console.WriteLine($"!! {message} !!");
        }
    }
}
