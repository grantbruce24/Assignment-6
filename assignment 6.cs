using System;

namespace Assignment6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---- question 1 ----");
            sayHello("Grant");

            Console.WriteLine();
            Console.WriteLine("---- question 2 ----");
            int biggerNumber = getBigger(12, 30);
            Console.WriteLine("Bigger number: " + biggerNumber);

            Console.WriteLine();
            Console.WriteLine("---- question 3 ----");
            string gradeLetter = getLetterGrade(84.6m);
            Console.WriteLine("Grade: 84.6 gives a " + gradeLetter);

            Console.WriteLine();
            Console.WriteLine("---- question 4 ----");
            bool passed = passOrFail(79.5m);
            Console.WriteLine("Did the student pass? " + passed);

            Console.WriteLine();
            Console.WriteLine("---- question 5 ----");
            decimal avg = averageOfThree(80, 95, 70);
            Console.WriteLine("Average of 80, 95, and 70 is " + avg);

            Console.WriteLine();
            Console.WriteLine("---- end of program ----");
        }

        // question 1 - void
        static void sayHello(string name)
        {
            Console.WriteLine("Hello " + name + ", let's make some functions!");
        }

        // question 2 - int
        static int getBigger(int num1, int num2)
        {
            if (num1 > num2)
            {
                return num1;
            }
            else
            {
                return num2;
            }
        }

        // question 3 - string
        static string getLetterGrade(decimal score)
        {
            string letter = "";

            if (score >= 90)
            {
                letter = "A";
            }
            else if (score >= 80)
            {
                letter = "B";
            }
            else if (score >= 70)
            {
                letter = "C";
            }
            else if (score >= 60)
            {
                letter = "D";
            }
            else
            {
                letter = "F";
            }

            return letter;
        }

        // question 4 - bool
        static bool passOrFail(decimal grade)
        {
            if (grade >= 75)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // question 5 - decimal
        static decimal averageOfThree(int a, int b, int c)
        {
            decimal total = a + b + c;
            decimal avg = total / 3;
            return avg;
        }
    }
}
