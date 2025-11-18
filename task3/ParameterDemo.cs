public class ParameterDemo
{
    // Method 1: Increase number by 10 using ref
    public void Increase(ref int number)
    {
        number += 10;
    }

    // Method 2: Assign full name using out parameter
    public void GetFullName(out string fullname)
    {
        fullname = "NirmitWagle";       }

    // Method 3: Sum all numbers using params
    public int SumAll(params int[] numbers)
    {
        int total = 0;
        foreach (int num in numbers)
        {
            total += num;
        }
        return total;
    }
}