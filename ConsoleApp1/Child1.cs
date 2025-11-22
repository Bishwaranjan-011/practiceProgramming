namespace ConsoleApp1
{
    internal class Child1 : Base
    {
        public Child1(int a) : base(a)
        {
            Console.WriteLine("Child1 class");
        }
        public void Test3()
        {
            Console.WriteLine("Method 3");
        }
        static void Main()
        {
            Object obj = new Object();
            Console.WriteLine(obj.Equals(obj));
            Console.WriteLine(obj.GetHashCode());
            Console.WriteLine(obj.ToString());
            Console.WriteLine(obj.GetType());
            Child1 ch = new Child1(50);
            Console.WriteLine(ch.GetType());
            ch.Test1();
            ch.Test2();
            ch.Test3();
        }
    }
}
