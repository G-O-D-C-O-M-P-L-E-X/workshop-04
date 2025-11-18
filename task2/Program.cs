
﻿using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object of Calculator
        Calculator calc = new Calculator();

        // Call PrintWelcome
        calc.PrintWelcome();

        // Call Add()
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        // Call Multiply() with both parameters
        int product1 = calc.Multiply(5, 4);
        Console.WriteLine("Multiplication (two numbers): " + product1);

        // Call Multiply() using default optional parameter
        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (default num2=1): " + product2);
    }
}
