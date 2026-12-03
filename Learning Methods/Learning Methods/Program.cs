using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace Learning_Methods
{
    internal class Program
    {
        //**************************************************************************************************************************

        /* // How to create and call a void method (Just does steps of codes and doesn't return a value)
        static void Main(string[] args)
        {
            name();
        }

        static void name()
        {
            Console.WriteLine("Hello Methods!");
        }
        */

        //**************************************************************************************************************************

        /* // How to create and call a non-void method (must return a value)
        static void Main(string[] args)
        {
            Console.WriteLine(name());
            // |OR|
            string result = name();
            Console.WriteLine(result);
        }

        static string name()
        {
            return "Hi";
        }
        */

        //**************************************************************************************************************************

        /* // How to send varibles data to a method
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double y = double.Parse(Console.ReadLine());

            Console.WriteLine(x + " + " + y + " = " + add(x, y));
            // |OR|
            double result = add(x, y);
            Console.WriteLine(x + " + " + y + " = " + result);
        }

        static double add(double num1, double num2) // Note that it's not obligable to write the same varible names here of the called variables 
        {                                           //                (as we transfer the value of the variables only)
            return num1 + num2;
        }
        */

        //**************************************************************************************************************************

        /* // Calling method into another method
        static void Main(string[] args)
        {
            double x = 5;
            double y = 4;
            name(x, y);
        }

        static void name(double x, double y)
        {
            Console.WriteLine(add(x,y));
        }
        static double add(double x, double y)
        {
            return x + y;
        }
        */

        //**************************************************************************************************************************

        /* // Methods overloading
        static void Main(string[] args)
        {
            double x = 5;
            double y = 1;
            double z = 2;
            Console.WriteLine("For 2 numbers: " + add2Minus3(x, y));
            Console.WriteLine("For 3 numbers: " + add2Minus3(x, y, z));
        }
        static double add2Minus3(double x, double y)
        {
            return x + y;
        }
        static double add2Minus3(double x, double y, double z)
        {
            return x + y - z;
        }
        */

        //**************************************************************************************************************************

        /* // Creating a method with default parameters
        static void ThisMethod(string fname = " Donald will come to the class after playing football")
        {
            Console.WriteLine(fname);
        }
        static void Main(string[] args)
        {
            ThisMethod();
            ThisMethod();
            ThisMethod();
        }
        */

        //**************************************************************************************************************************

        /*
        static double add(double result, double num)
        {
            return result + num;
        }
        static void Main(string[] args)
        {
            double result = 0;
            try
            {
                for (int i = 0; ; i++)
                {
                    Console.Write("Enter a number: ");
                    double num = double.Parse(Console.ReadLine());
                    result = add(result, num);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("The result is: " + result);
            }
        }
        */

        //**************************************************************************************************************************

        /*
        static void Main(string[] args)
        {
            double num1, num2;
            Console.WriteLine("Enter 1st number: ");
            Console.Write("\t>> ");
            num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter 2nd number: ");
            Console.Write("\t>> ");
            num2 = double.Parse(Console.ReadLine());
            Console.WriteLine(calc(num1, num2) == calc(num1) ? "Zero doesn't change the value, idiot!" : calc(num1, num2));

            
        }
        static double calc(double x, double y = 0)
        {
            x += y;
            return x;
        }
        */

        //**************************************************************************************************************************

        static void Main(string[] args)
        {
            Console.Write("Enter how many numbers will be added:\n\t>>> ");
            int length = int.Parse(Console.ReadLine());
            double[] numbers = new double[length];
            for (int i = 1; i <= length; i++)
            {
                string suffix = GetOrdinalSuffix(i);
                Console.Write($"Enter the {i}{suffix} number:\n\t>>> ");
                numbers[i - 1] = double.Parse(Console.ReadLine());
            }
            Console.WriteLine($"The result = {getSum(numbers)}");
        }

        static string GetOrdinalSuffix(int number)
        {
            if (number % 100 >= 11 && number % 100 <= 13)
            {
                return "th";
            }
            return (number % 10) switch
            {
                1 => "st",
                2 => "nd",
                3 => "rd",
                _ => "th",
            };
        }

        static double getSum(params double[] x)
        {
            double result = 0;
            foreach (int i in x)
            {
                result += i;
            }

            return result;
        }

        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************



        //**************************************************************************************************************************

    }
}
