// See https://aka.ms/new-console-template for more information
using dotNetPractice;
using System;

Console.WriteLine("----------------------------------------------");
Console.WriteLine("----------------Inheritance-------------------");


var cal = new Calculator(50, 20);

//Console.WriteLine($"Addition Result is : {cal.Add()}");
//Console.WriteLine($"Subtraction Result is : {cal.Subtract()}");
Console.WriteLine(cal.DoAllOperations());

Console.WriteLine("-------Results using Calculator Instance-------");

var calPro = new CalculatorPro(10,20);
Console.WriteLine(calPro.DoAllOperations());



//Console.WriteLine($"Power result is : {calPro.Power2()}");
//Console.WriteLine($"Power result is : {calPro.PowerX()}");

//Console.WriteLine($"Addition result is : {calPro.Add()}");

Console.WriteLine("----------------------------------------------");
//var Penguin = new Penguin();
//Penguin.Eat();
//Penguin.LayEgg();
//Penguin.Swim();

var animal = new Animals();
animal.Eat();

var cat =  new Cat();
cat.Eat();

var bird = new Bird();
bird.Eat();

var Penguin = new Penguin();
Penguin.Eat();

Console.WriteLine("----------------------------------------------");
Console.WriteLine("----------------BankAccount Example-----------");
var bankAccount = new BankAccount(150.0F);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
bankAccount.Deposit(100);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
bankAccount.Withdraw(50);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
bankAccount.Withdraw(500);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");



