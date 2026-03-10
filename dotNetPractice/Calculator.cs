using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    internal class Calculator
    {
        protected int firstNumber;
        protected int secondNumber;

        public Calculator() { }
        public Calculator(int  firstNumber, int secondNumber)
        {
            this.firstNumber = firstNumber;
            this.secondNumber = secondNumber;
        }

        public int Add() => firstNumber + secondNumber;
        public int Subtract () => firstNumber - secondNumber;
    }
}
