// See https://aka.ms/new-console-template for more information
using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(Mul(10, 20));
            Console.WriteLine(division(100,10));

            int Mul(int firstNumber, int secondNumber) => firstNumber + secondNumber;

            double division(double firstNumber, double secondNumber) => firstNumber /secondNumber;
        }

        
    }
}