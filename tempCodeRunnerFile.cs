using System;


public class ReverseString
{
    public static void Main(string[] args)
    {
 Console.Write("Enter a string: ");
  String str=Console.ReadLine();
 
   for(int i=str.Length-1;i>=0;i--)//for loop to reverse the string
   {
   Console.Write(str[i]);//
   }
   
    }
}