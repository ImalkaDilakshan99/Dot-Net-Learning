// See https://aka.ms/new-console-template for more information
using dotNetPractice;
using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student("Imalka", 20, "ICT");

            Console.WriteLine(student1.getDetails());

            Console.WriteLine(student2.getDetails());
        }
    }
}