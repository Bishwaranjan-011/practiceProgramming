using System;

namespace ConsoleApp1
{
    internal class StaticCondemo
    {
        public static int x;
        public static int y;
        
        static StaticCondemo()
        {    
            x = 5;
            y = 9;
            Console.WriteLine("staticCondemo is called " + (x+y));
        }
        public static void Main() {
            Console.WriteLine("Second line to Execute");
            StaticCondemo cd = new StaticCondemo();
        }
    }
}
