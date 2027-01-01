using System;
class Palindrome
{
    public static void Main(string[] args)
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine() ?? "";
        String Rev = "";
    for(int i= str.Length -1; i>=0; i--)
        {
            Rev = Rev + str[i];
        }
        if(str == Rev)
        {
            Console.WriteLine("The string is a palindrome.");
        }
        else
        {
            Console.WriteLine("The string is not a palindrome.");
        }
        
    }
}