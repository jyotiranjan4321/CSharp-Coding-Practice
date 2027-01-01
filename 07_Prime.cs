using System;
namespace Demo
{
    class Prime
    {
        public static void Main()
        {
            Console.Write("Enter a number:");
            int a = int.Parse(Console.ReadLine());

            if (a <= 1)
            {
                Console.WriteLine("Not Prime");
                return;
            }
            bool isPrime = true;
            for (int i = 2; i < a; i++)
            {
                if (a % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                Console.WriteLine("Prime");
            }
            else
            {
                Console.WriteLine("Not Prime ");
            }
        }
    }
}