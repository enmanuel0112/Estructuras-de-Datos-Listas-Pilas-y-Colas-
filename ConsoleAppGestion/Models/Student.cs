using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppGestion.Models
{
    internal class Student
    {
        public string Name { get;  }
        public double Grade { get; }

        public Student(string name, double grade)
        {
            Name = name;
            Grade = grade;
        }

        public override string ToString()
        {
              return $"Student: {Name}, | Grade: {Grade}";
        }
    }
}
