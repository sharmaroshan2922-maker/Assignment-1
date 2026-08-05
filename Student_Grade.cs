using System;


namespace Assignment_1
{
    internal class Class4
    {
        public static void Main5(String[] args)
        {
            Console.Write("Enter the Marks Of Student := ");
            int a = Convert.ToInt32(Console.ReadLine());



            if (a > 90 && a <= 100)
            {
                Console.Write("Candidate passed with O grade");
            }
            else if (a > 80 && a <= 90)
            {
                Console.Write("Candidate Passed with A+ grade");


            }
            else if (a > 70 && a <= 80)
            {
                Console.Write("Candidate passed with A grade");
            }
            else if (a > 60 && a <= 70)
            {
                Console.Write("Candidate passed with B+ grade");
            }
            else if (a > 50 && a <= 60)
            {
                Console.Write("Candidate passed with B grade");
            }
            else if (a < 50 && a > 0)
            {
                Console.Write("Sorry! Candidate Failed the Exam");
            }
            else
            {
                Console.Write("Enter Correct Marks!");
            }
        }
    }
}
