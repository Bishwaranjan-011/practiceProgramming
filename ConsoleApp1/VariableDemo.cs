namespace ConsoleApp1
{
    internal class VariableDemo
    {
        int x;
        static int y = 200;
        const float pi = 3.14f;
        readonly bool flag;
        public VariableDemo(int x, bool flag)
        {
            this.x = x;
            this.flag = flag ;
        }
        static void Main()
        {
            VariableDemo vd = new VariableDemo(50,true);
            VariableDemo vd1 = new VariableDemo(500, false);
            Console.WriteLine(y);
            Console.WriteLine(vd.x + " " + vd1.x);
            Console.WriteLine(pi);
            Console.WriteLine(vd.flag + " " + vd1.flag);
        }
    }
}
