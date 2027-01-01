using System;
class Fibonacci
{
    public static void Main(string[] args)
    {
        Console.Write("Enter the number of terms: ");
        int terms = int.Parse(Console.ReadLine() ?? "0");
        int first = 0, second = 1, next;

        Console.WriteLine("Fibonacci Series:");
        for (int i = 0; i < terms; i++)
        {
            if (i <= 1)
                next = i;
            else
            {
                next = first + second;
                first = second;
                second = next;
            }
            Console.Write(next + " ");
        }
    }
}