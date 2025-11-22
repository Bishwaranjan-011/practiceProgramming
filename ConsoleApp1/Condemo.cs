using System;

namespace ConsoleApp1
{
    internal class Condemo
    {
        public Condemo()
        {
            Console.WriteLine("An Explicit Constructor Execute");
        }
        static void Main()
        {
            Condemo C = new Condemo();
            Condemo C1 = new Condemo();
            Condemo C2 = new Condemo();
        }
    }
}
