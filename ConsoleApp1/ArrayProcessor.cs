using System;

namespace ConsoleApp1
{
    internal class ArrayProcessor
    {
      public void Process(int[] numbers)
      {
         Console.Write("Processing Integer Array: ");
         foreach (int num in numbers)
         {
           Console.Write(num + " ");
         }
         Console.WriteLine();
      }
      
      public void Process(string[] names)
      {
         Console.Write("Processing string array: ");
         foreach(string name in names)
         {
            Console.Write(name + " ");
         }
         Console.WriteLine();
      }

      static void Main()
      {
            int[] intArray = { 10, 20, 30 };
            string[] strArray = { "BISWA", "Santosh", "Rasmi" };

            ArrayProcessor Processor = new ArrayProcessor();
            Processor.Process(intArray);
            Processor.Process(strArray);
            
      }
       
    }
}
