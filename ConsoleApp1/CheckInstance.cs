using System;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp1;
internal class CheckInstance
{
    int i;
    bool b;
    public CheckInstance()
    {
        i = 2;
        b = true;
    }
    static void Main()
    {
        CheckInstance c = new CheckInstance();
        Console.WriteLine(c.i);
        Console.WriteLine(c.b);
    }
}