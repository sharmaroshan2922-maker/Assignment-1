using System;

namespace Assignment_1
{
    internal class Class8
    {
        static void Main8(string[] args)
        {

            Console.Write("Enter Number: ");
            int num = int.Parse(Console.ReadLine());

            int original = num;
            int reverse = 0;

            while (num > 0)
            {
                int digit = num % 10;
                reverse = reverse * 10 + digit;
                num = num / 10;
            }

            if (original == reverse)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not Palindrome");
            }
        }
    }
}

