using System;

class PositiveNegativeZero
{
    static void Main3()
    {
        
        int num;

      
        Console.Write("Enter a Number: ");
        num = Convert.ToInt32(Console.ReadLine());

        
        if (num > 0)
        {
            Console.WriteLine("The number is Positive.");
        }
        else if (num < 0)
        {
            Console.WriteLine("The number is Negative.");
        }
        else
        {
            Console.WriteLine("The number is Zero.");
        }
    }
}