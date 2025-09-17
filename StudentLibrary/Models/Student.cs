using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentLibrary
{
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Year { get; set; }
        public double GPA { get; set; }

        public Student(int id, string name, string course, int year, double gpa)
        {
            ID = id;
            Name = name;
            Course = course;
            Year = year;
            GPA = gpa;
        }
    }
}