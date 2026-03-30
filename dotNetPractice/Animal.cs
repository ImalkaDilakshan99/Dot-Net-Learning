using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    public abstract class Animal
    {
        protected string name;
        public void MakeSound()
        {
            Console.WriteLine("The animal is making a sound");
        }

        public abstract void Eat();
        //{
        //    Console.WriteLine("The animal is eating");
        //}

    }

    public class Dog : Animal
    {
        public override void Eat()
        {
            Console.WriteLine("The dog is eating..");
        }
    }

    public class Birds : Animal
    {
        public override void Eat()
        {
            Console.WriteLine("You are about to feed a birds. What fo you want to give it?");
            var food = Console.ReadLine();
            Console.WriteLine($"The birds is eating {food}");
        }
    }
}
