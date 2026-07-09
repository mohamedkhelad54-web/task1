using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
   internal  static class people
    {
         static people()
        {
            Console.WriteLine("hhhhhhhh");    
        }
        private static string name { get; set; }
        public static void  setname(string s)
        {
            name = s;
        }
        public static string getname()
        {
            return name;
        }

    }
}
