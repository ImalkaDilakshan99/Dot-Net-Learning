using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    internal class BankAccount
    {
        float balance;

        public float Balance
        {
            get { return balance; } 
        }
        public BankAccount(float initialBalance)
        {
            this.balance = initialBalance;
        }

        public void Deposit(float amount)
        {
            balance += amount;
        }

        public void Withdraw(float amount)
        {
            if (amount > balance)
                Console.WriteLine("The balace is less than requested amount!!");
            else
                balance-=amount;
        }
    }
}
