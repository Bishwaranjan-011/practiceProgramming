using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ParaCondemo
    {
        int x;
        public ParaCondemo(int i) 
        {
          Console.WriteLine("Parameterized Constructor called " + i);
          x = i;
        }
        void Display()
        {
            Console.WriteLine("The value of x : " + x);
        }
        public static void Main()
        {
            ParaCondemo p = new ParaCondemo(2 * 2);
            ParaCondemo p1 = new ParaCondemo(4 * 4);
            p1.Display();
            p.Display();

        }
    }
}
