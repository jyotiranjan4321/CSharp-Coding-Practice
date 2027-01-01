using System;
public class ReverseNumber
{
    public static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int num=int.Parse(Console.ReadLine()??"0");
        int rev=0;
        while(num>0)
        {
            int rem=num%10;
            rev=rev*10+rem;
            num/=10;
        }
        Console.WriteLine("The reverse of the number is: "+rev);
    }
}