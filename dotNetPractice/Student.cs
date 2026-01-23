using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    internal class Student
    {
        private String name="John";
        int grade;
        String department;

        //constructor
        public Student(String name, int grade, String department)
        {
            this.name = name;
            this.grade = grade;
            this.department = department;
        }

        //default Constructor
        public Student() { }
        
        public String getDetails() {

            return $"{name} grade is {grade} from {department}";
        }
    }
}
