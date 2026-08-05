using System;

namespace Assignment_1
{
    internal class Class6

    {
        static void Main6(string[] args)
        {
            Console.WriteLine("Enter n");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Even no.");
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write($"{i} ");
                }
            }

            Console.Write("odd no.");
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 != 0)
                {
                    Console.Write($"{i} ");
                }
            }


        }
    }
}

