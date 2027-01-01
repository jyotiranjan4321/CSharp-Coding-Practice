// using System;
// public class ReverseString
// {
//     public static void Main(string[] args)
//     {
//  Console.WriteLine("Enter a string: ");
//   String str=Console.ReadLine();// string str = Console.ReadLine() ?? ""; // Handle null input
//   String Rev="";
//    for(int i=str.Length-1;i>=0;i--)//for loop to reverse the string
//    {
//     Rev=Rev+str[i];//
//    }
//    Console.WriteLine("Reverse of the string is: "+Rev);
//     }
// }


//# BY USING StringBuilder.


// using System;
// using System.Text;

// public class ReverseString
// {
//     public static void Main(string[] args)
//     {
//         Console.WriteLine("Enter a string:");

//         string str = Console.ReadLine() ?? "";

//         StringBuilder Rev = new StringBuilder();

//         for (int i = str.Length - 1; i >= 0; i--)
//         {
//             Rev.Append(str[i]); // Append character to StringBuilder
//         }

//         Console.WriteLine("Reverse of the string is: " + Rev);
//     }
// }



//#Directly prints characters in reverse order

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