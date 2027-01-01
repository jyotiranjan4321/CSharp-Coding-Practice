using System;
class Factorial
{
    public static void Main(String[] args)
    {
        Console.Write("Enter a number: ");
        int num = int.Parse(Console.ReadLine() ?? "0");
        int fact=1;
        for(int i=2;i<=num;i++)
        {
            fact=fact*i;
        }       
        Console.WriteLine("The factorial of the number is: "+fact);
    }
}