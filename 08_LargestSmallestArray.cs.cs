// using System;
// class LargeSmallArray
// {
//     public static void Main(String[] args)
//     {
//         int [] arr={9,11,13,15,17,19};
//         int max=arr[0];
//         int min=arr[0];
//         for(int i = 1; i < arr.Length; i++)
//         {
//             if(arr[i] > max)
//             {
//                 max = arr[i];
//             }
//             if(arr[i] < min)
//             {
//                 min = arr[i];
//             }
            
//         }
//             Console.WriteLine("Largest number is: " + max);
//             Console.WriteLine("Smallest number is: " + min);
//     }
// }


using System;
class LargeSmallArray
{
    public static void Main(String[] args)
    {
        int [] arr= new int[5];
        Console.WriteLine("Enter 5 numbers: ");
        // int n=int.Parse(Console.ReadLine()??"0");
        for(int a=0;a<5;a++)//loop for taking input from user
        {
            arr[a]=int.Parse(Console.ReadLine()??"0");//taking input from user
        }
        
        int max=arr[0];
        int min=arr[0];
        for(int i = 1; i < arr.Length; i++)
        {
            if(arr[i] > max)
            {
                max = arr[i];
            }
            if(arr[i] < min)
            {
                min = arr[i];
            }
            
        }
            Console.WriteLine("Largest number is: " + max);
            Console.WriteLine("Smallest number is: " + min);
    }
}