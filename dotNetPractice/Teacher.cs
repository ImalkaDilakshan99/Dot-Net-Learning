using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    public interface ITeacher
    {
        void Teach();
        void TakeExam();

    }

    public class BachelorTeacher : ITeacher
    {
        public void TakeExam()
        {
            Console.WriteLine("The bachelor teacher is taking exam");
        }

        public void Teach()
        {
            Console.WriteLine("The bachelor teacher is teaching");
        }
    }
    public class MasterTeacher : ITeacher
    {
        public void TakeExam()
        {
            Console.WriteLine("The master teacher is taking exam");
        }

        public void Teach()
        {
            Console.WriteLine("The master teacher is teaching");
        }
    }

    public class Students
    {
        public void Study()
        {
            Console.WriteLine("The student is studying");
        }

        public void Register()
        {
            Console.WriteLine("The student is registered");
        }
    }

    public class BachelorStudent : Students
    {

    }

    public class MasterStudent : Students, ITeacher
    {
        public void TakeExam()
        {
            Console.WriteLine("The master student is taking exam");
        }

        public void Teach()
        {
            Console.WriteLine("The master student is teaching");
        }
    }
}
