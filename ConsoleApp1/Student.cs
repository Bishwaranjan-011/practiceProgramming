using System;

namespace ConsoleApp1
{
    class Student
    {
        public int Age;
        public string Name;

        public Student(int age, string name)
        {
            Age = age;
            Name = name;
        }

    }
    class DisplayService
    {
        public void Display(Student s)
        {
            Console.WriteLine("Student Name: " + s.Name + ", Age: " + s.Age);
        }
        public void Display(Student[] Students)
        {
            Console.WriteLine("Student List: ");
            foreach (Student s in Students) {
                Console.WriteLine("Name: " + s.Name + ", Age: " + s.Age);
            }
        }
    }
    class Proo
    {
        static void Main()
        {
            Student s1 = new Student(23,"BISWA");
            Student s2 = new Student(24, "Santosh");

            DisplayService display = new DisplayService();
            display.Display(s1);

            Console.WriteLine();

            Student[] students = {s1, s2};
            display.Display(students);
        }
    }
}
