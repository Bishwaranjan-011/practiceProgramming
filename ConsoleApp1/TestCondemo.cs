using System;
using System.Runtime.CompilerServices;

namespace ConsoleApp1
{
    class TestCondemo
    {
        public int x = 100;

    }

    class Second
    {
        public int x;
        public Second(int x) { 
          this.x = x;
        }
    } 

    class Check
    {
        public static void Main()
        {
            TestCondemo T1 = new TestCondemo();
            TestCondemo T2 = new TestCondemo();
            TestCondemo T3 = new TestCondemo();
            Console.WriteLine(T1.x +" "+T2.x+" "+ T3.x );

            Second s1 = new Second(100);
            Second s2 = new Second(200);
            Second s3 = new Second(300);
            Console.WriteLine(s1.x + " " + s2.x + " " + s3.x);
        }
    }
}
