using Student_Filtering_System;
using System;
using System.Collections.Generic;

namespace StudentFilteringSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student("Janaki", 96, 17),
                new Student("Ram", 80, 19),
                new Student("Sita", 55, 16),
                new Student("Tae", 45, 18),
                new Student("Rj", 65, 20),
                new Student("Arjun", 75, 17),
            };

            Predicate<Student> highMarks = s => s.Marks > 60;
            List<Student> result1 = students.FindAll(highMarks);

            Console.WriteLine("Students with Marks > 60 :");

            foreach (Student s in result1)
            {
                Console.WriteLine(s.Name);
            }
            Console.WriteLine("");

            Predicate<Student> ageLess = s => s.Age < 18;
            List<Student> result2 = students.FindAll(ageLess);

            Console.WriteLine("Students with Age < 18 :");

            foreach (Student s in result2)
            {
                Console.WriteLine(s.Name);
            }
            Console.WriteLine("");

            Predicate<Student> nameStartsA = s => s.Name.StartsWith("A");
            List<Student> result3 = students.FindAll(nameStartsA);

            Console.WriteLine("Students whose name starts with 'A' : ");

            foreach (Student s in result3)
            {
                Console.WriteLine(s.Name);
            }
            Console.WriteLine("");

            bool anyFail = students.Exists(s => s.Marks < 50);
            Console.WriteLine("Is there any student with marks < 50 ? ");
            Console.WriteLine(anyFail);

        }
    }
}
