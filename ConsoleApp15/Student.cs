using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Student
    {
      
        private static int _autoIncrementId = 1;


        public Student(string name, int age, char grade)
        {
           
            Id = _autoIncrementId++;
            Name = name;
            Age = age;
            Grade = grade;
        }


        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public char Grade { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Ad: {Name}, Yaş: {Age}, Not: {Grade}";
        }
    }
}