using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    internal class CalculatorPro : Calculator
    {
        //int firstNumber;
        //int secondNumber;

        public CalculatorPro(int firstNumber, int secondNumber) : base()
            //base(firstNumber,secondNumber)
        {
            this.firstNumber = firstNumber;
            this.secondNumber = secondNumber;
        }

        public double Power2()
        {
            return Math.Pow(firstNumber, 2);
        }

        public double PowerX()
        {
            return Math.Pow(firstNumber, secondNumber);
        }

        public override String DoAllOperations()
        {
            return
            //$"Addition is: {Add()}\n" +
            //$"Substraction is {Subtract()}\n" +
            $"{base.DoAllOperations()}" +
                $"\n Power2 is {Power2()}\n" +
                $"PowerX is {PowerX()}";
        }
    }
}
