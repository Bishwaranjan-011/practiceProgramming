using System;

namespace ConsoleApp1
{
    internal class Person
    {
        public string Name;
        public int Age;
        public string Gender;

        public Person(string name, int age, string gender)
        {
            Name = name;
            Age = age;
            Gender = gender;
        }

        public virtual void Display()
        {
            Console.WriteLine(Name);
            Console.WriteLine(Age);
            Console.WriteLine(Gender);
        }
    }
    class Employee : Person
    {
        public string Dept;
        public double Sal;

        public Employee(string name, int age, string gender, string dept, double sal) : base(name, age, gender)
        {
            Dept = dept;
            Sal = sal;
        }

        public override void Display() {
            base.Display();
            Console.WriteLine("Department: " + Dept);
            Console.WriteLine("Salary: " + Sal);
        }
    }
    class Doctor : Employee
    {
      
        public string Specialization;

        public Doctor(string name, int age, string gender, string department, double salary, string specialization)
            : base(name, age, gender, department, salary)
        {
            Specialization = specialization;
        }
        public override void Display()
        {
          
            base.Display();
       
            Console.WriteLine("Specialization: " + Specialization);
            Console.WriteLine("---------------------------------");
        }
    }
    class Test
    {
        static void Main()
        {
       
            Doctor d1 = new Doctor("Vaibhav", 30, "Male", "Medical", 85000, "Cardiologist");
            Doctor d2 = new Doctor("Gaurav", 28, "Male", "Medical", 78000, "Neurologist");
            Doctor d3 = new Doctor("Utkarsh", 35, "Male", "Medical", 95000, "Orthopedic");

            d1.Display();
            d2.Display();
            d3.Display();
        }
    }
}
