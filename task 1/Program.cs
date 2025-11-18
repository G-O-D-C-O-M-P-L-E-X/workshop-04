﻿using System;

namespace task_1
{
class Program
{
    static void Main(string[] args)
    {
        // Create first student object
        Student s1 = new Student();
        s1.Name = "Nirmit";
        s1.Age = 20;
        s1.Address = "Brt";

        // Create second student object
        Student s2 = new Student();
        s2.Name = "Ram";
        s2.Age = 22;
        s2.Address = "Itahari";

        // Display field values of first student
        Console.WriteLine("---- Student 1 Details ----");
        Console.WriteLine("Name: " + s1.Name);
        Console.WriteLine("Age: " + s1.Age);
        Console.WriteLine("Address: " + s1.Address);

        // Display field values of second student
        Console.WriteLine("\n---- Student 2 Details ----");
        Console.WriteLine("Name: " + s2.Name);
        Console.WriteLine("Age: " + s2.Age);
        Console.WriteLine("Address: " + s2.Address);

        // Print static field
        Console.WriteLine("\nSchool Name (Static Field): " + Student.SchoolName);
    }
}
}