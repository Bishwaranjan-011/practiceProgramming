using System;
using System.Security.Cryptography;

namespace ConsoleApp1
{
    internal class CopyConDemo
    {
        int x;
        
        public CopyConDemo(int a)
        {
            x = a;
           
        }
        public CopyConDemo(CopyConDemo y)
        {
            x = y.x;
        }
        void copy()
        {
            Console.WriteLine("value of x is : " + x);
        }

        public static void Main()
        {
            CopyConDemo cp = new CopyConDemo(10);
            cp.copy();
            CopyConDemo cp1 = new CopyConDemo(cp);
            cp1.copy();
            CopyConDemo cp2= new CopyConDemo(cp);
            cp2.copy();
        }
    }
}
