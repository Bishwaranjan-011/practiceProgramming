using System;

namespace ConsoleApp1
{
    internal class ConstDemo
    {
        static int x;
        int y;
       static ConstDemo()
       {
          Console.WriteLine("Static Constructor is called: " + x);
       }
       
       public ConstDemo(int y)
       {
          this.y = y;
          Console.WriteLine("NonStatic Constructor called: " + y);
       }

        public static void Main()
        {
            Console.WriteLine("main method");
            ConstDemo cd1 = new ConstDemo(100);
            Console.WriteLine(x);
            Console.WriteLine(cd1.y);
        }
    }
}
