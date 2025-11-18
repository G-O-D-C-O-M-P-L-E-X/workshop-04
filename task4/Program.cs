
﻿using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating object using default constructor
        Player p1 = new Player();

        // Creating object using parameterized constructor
        Player p2 = new Player("Messi", 10, 100);

        // Print values for object created using default constructor
        Console.WriteLine("\n--- Player 1 Details ---");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        // Print values for object created using parameterized constructor
        Console.WriteLine("\n--- Player 2 Details ---");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
    }
}
