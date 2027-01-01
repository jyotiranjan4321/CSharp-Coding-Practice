using System;
class SecondLargestArray
{
    public static void Main(String[] args)
    {
        int [] arr= new int[5];
        Console.WriteLine("Enter 5 numbers: ");
        for(int a=0;a<5;a++)//loop for taking input from user
        {
            arr[a]=int.Parse(Console.ReadLine()??"0");//taking input from user
        }
         Array.Sort(arr);
        int max=arr[0];
        int secondMax=arr[0];
        for(int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
                secondMax = arr[i - 1];
            }
        }
        Console.WriteLine("Largest number is: " + max);

        Console.WriteLine("Second Largest number is: " + secondMax);
    }
}