using System;
namespace ConsoleApp1
{
    internal class Multithred
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }
    
        static void Main()
        {
            Multithred calc = new Multithred();

            int result1 = calc.Add(10, 20);
            int result2 = calc.Add(10, 20, 30);

            Console.WriteLine("Add(10, 20): " + result1);
            Console.WriteLine("Add(10, 20, 30): " + result2);
        }
    }

}

