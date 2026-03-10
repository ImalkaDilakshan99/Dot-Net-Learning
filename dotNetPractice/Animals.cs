using System;
using System.Collections.Generic;
using System.Text;

//inheritance

namespace dotNetPractice
{
    public class Animals
    {
        public virtual void Eat()
        {
            Console.WriteLine("Animal is eating food!!");
        }
        
        
    }

    public class Cat : Animals
    {
        public override void Eat()
        {
            Console.WriteLine("Cat is eating meat");
        }
        public void Mewo()
        {
            Console.WriteLine("My cat is Mewoing");
        }
    }

    public class Bird : Animals {
        public override void Eat()
        {
            Console.WriteLine("Bird is eating seed");
        }
        public void LayEgg()
        {
            Console.WriteLine("My bird is laying eggs");
        }
    }

    public class Penguin : Bird
    {
        public void Swim()
        {
            Console.WriteLine("penguin is swim");
        }
    }
}
