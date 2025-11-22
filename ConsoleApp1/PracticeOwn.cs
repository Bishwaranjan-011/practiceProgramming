namespace ConsoleApp1
{
    internal class PracticeOwn
    {
        int a;
        bool b;
        double c;

        public PracticeOwn(int x, bool b, double y)
        {
            this.a = x;
            this.b = b;
            this.c = y;
            Console.WriteLine($"value of abc is: {x} , {b} , {y} ");
        }

        public void own(int f , bool r, double d)
        {
            Console.WriteLine($"The value of method is : {f}, {r}, {d}");
        }


        static void Main()
        {
            PracticeOwn po = new PracticeOwn(10, true, 12.21);
            po.own(30, false , 43.23);
        }
    }
}
