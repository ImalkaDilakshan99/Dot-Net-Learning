using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    internal class Student
    {
        #region Fields
        private String name = "John";
        int grade;
        String department;
        #endregion

        #region Property
        public String Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    name = value;
            }
        }

        public int Grade
        {
            get;
            set
            {
                if (value > 0)
                    grade = value;
            }
        }

        public String Department
        {
            get { return department; }
            set { department = value; }
        }
        #endregion

        #region Constructors
        //constructor
        public Student(String name, int grade, String department)
        {
            this.name = name;
            this.grade = grade;
            this.department = department;
        }

        //default Constructor
        public Student() { }
        #endregion

        #region Methods
        public String getDetails()
        {

            return $"{name} grade is {grade} from {department}";
        }
        #endregion
    }
}
