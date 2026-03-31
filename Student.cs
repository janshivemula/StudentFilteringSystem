using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Filtering_System
{
    internal class Student
    {
        public string Name;
        public int Marks;
        public int Age;

        public Student(string name, int marks, int age)
        {
            Name = name;
            Marks = marks;
            Age = age;
        }
    }
}
