public class Calculator
{
    // Method 1: Prints Welcome Message
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // Method 2: Add two numbers
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Method 3: Multiply two numbers (num2 is optional)
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}