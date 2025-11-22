using System;

namespace ConsoleApp1
{
     internal class AccesDemo
     {
        public void Test1(){
        Console.WriteLine("public");
        }
        private void Test2()
        {
            Console.WriteLine("Private");
        }
		protected void Test3()
		{
			Console.WriteLine("Protected");
		}
		private protected void Test4()
		{
			Console.WriteLine("Private Pro");
		}

		internal void Test5()
		{
			Console.WriteLine("internal");
		}

		internal protected void Test6()
		{
			Console.WriteLine("inter proct");
		}
		// Accessing from same class
		//public static void Main() { 
       
        // AccesDemo ad = new AccesDemo();
        //    ad.Test1();
		//	ad.Test2();
		//	ad.Test3();
		//	ad.Test4();
		//	ad.Test5();
		//	ad.Test6();
	   
       //}
    }
	internal class Two : AccesDemo
	{
		// Accessing from child class
		public static void Main()
		{
			AccesDemo ad = new AccesDemo();
			ad.Test1();
			ad.Test5();
			ad.Test6();
		}
	}

	//public class Three
	//{
	//	// Acessing From Non-Child cls
	//	public static void Main()
	//	{
	//		AccesDemo cd = new AccesDemo();
	//		cd.Test1();
	//		cd.Test5();
	//		cd.Test6();
	//	}
	//}

}
