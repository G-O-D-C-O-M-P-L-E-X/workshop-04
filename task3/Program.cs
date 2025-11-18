﻿using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object
        ParameterDemo pd = new ParameterDemo();

        // 1. Test Increase(ref)
        int value = 20;
        Console.WriteLine("Original value: " + value);
        pd.Increase(ref value);
        Console.WriteLine("After Increase: " + value);

        // 2. Test GetFullName(out)
        string fullName;
        pd.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        // 3. Test SumAll(params)
        int sum = pd.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + sum);
    }
}