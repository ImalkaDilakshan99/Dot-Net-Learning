// See https://aka.ms/new-console-template for more information
using dotNetPractice;
using System;

Console.WriteLine("----------------------------------------------");
Console.WriteLine("----------------Inheritance-------------------");


var cal = new Calculator(50, 20);

Console.WriteLine($"Addition Result is : {cal.Add()}");
Console.WriteLine($"Subtraction Result is : {cal.Subtract()}");

var calPro = new CalculatorPro(10,20);

Console.WriteLine($"Power result is : {calPro.Power2()}");
Console.WriteLine($"Power result is : {calPro.PowerX()}");

Console.WriteLine($"Addition result is : {calPro.Add()}");

Console.WriteLine("----------------------------------------------");
var Penguin = new Penguin();
Penguin.Eat();
Penguin.LayEgg();
Penguin.Swim();


