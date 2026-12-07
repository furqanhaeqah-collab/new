using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Week_7
{
    public class Program
    {
        private static UserUI _UI;
        static void Main(string[] args)
        {
            _UI = new UserUI();
            _UI.UserMenu();
        }
    }
}
