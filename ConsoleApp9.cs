using System;
using System.Collections.Specialized;
using Microsoft.Win32;
namespace ConsoleApp9
{
    internal class Program
    {
        static void grades()
        {
            Console.WriteLine("***************************\n");
            Console.WriteLine("Grades App\n");
            Console.Write("Enter a grade: ");
            int grade = int.Parse(Console.ReadLine());

            if (grade == 100)
            {
                Console.WriteLine("Wow! You pass with a 100!");
            }
            else if (grade < 0 || grade > 100)
            {
                Console.WriteLine("You cannot put a number above 100 or less then 0.");
            }
            else if (grade >= 90)
            {
                Console.WriteLine("Very Impressive!");
            }
            else if (grade >= 80)
            {
                Console.WriteLine("Excellent score!");
            }
            else if (grade < 60)
            {
                Console.WriteLine("You failed the test!");
            }
            else if (grade >= 60)
            {
                Console.WriteLine("You passed the test!");
            }
            else
            {
                Console.WriteLine("Enter a valid grade.");
            }
            Console.WriteLine("***************************\n");
        }


        static void postiveNegative()
        {
            Console.WriteLine("*****************\n");
            Console.WriteLine("Check if a number is postive or negative\n");
            Console.Write("Enter #: ");
            int num = int.Parse(Console.ReadLine());
            if (num == 0)
            {
                Console.WriteLine("ZERO!");
            }
            else if (num > 0)
            {
                Console.WriteLine("Postive number!");
                if (num % 2 == 0)
                {
                    Console.Write("the number is even!");
                }
                else
                {
                    Console.WriteLine("Number is odd!");
                }
            }
            else
            {
                Console.WriteLine("The number is negative..");
            }
        }

        static void prices()
        {
            bool isBuisness = false;
            double res;
            Console.WriteLine("*******************\n");
            Console.Write("Are you a buisness? (y/n): ");
            char Answer = char.Parse(Console.ReadLine());
            if (Answer == 'y' || Answer == 'Y')
            {
                Console.WriteLine("Logged in as buisness.");
                isBuisness = true;
                Console.Write("How much kwh are you using? ");
                double usuage = double.Parse(Console.ReadLine());
                if (usuage <= 300)
                {
                    res = usuage * 0.5 * 1.15;
                    Console.WriteLine("You owe $" + res);
                }
                else if (usuage <= 600)
                {
                    res = usuage * 0.7 * 1.15;
                    Console.WriteLine("You owe $" + res);
                }
                else if (usuage > 600)
                {
                    res = usuage * 1.15;
                    Console.WriteLine("You owe $" + res);
                }
            }
            else if (Answer == 'n' || Answer == 'N')
            {
                Console.WriteLine("Logged in as client.");
                isBuisness = false;
                Console.Write("How much kwh are you using? ");
                double usuage = double.Parse(Console.ReadLine());
                if (usuage <= 300)
                {
                    res = usuage * 0.5 * 1.05;
                    Console.WriteLine("You owe $" + res);
                }
                else if (usuage <= 600)
                {
                    res = usuage * 0.7 * 1.05;
                    Console.WriteLine("You owe $" + res);
                }
                else if (usuage > 600)
                {
                    res = usuage * 1.05;
                    Console.WriteLine("You owe $" + res);
                }
            }
           
        }
        static void Main()
        {
            // grades();
            //postiveNegative();
            prices();
        }
    }
}
