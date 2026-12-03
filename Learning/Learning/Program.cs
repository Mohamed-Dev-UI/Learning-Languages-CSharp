using System.ComponentModel.DataAnnotations;
using System.Threading.Channels;
using System.Threading.Tasks.Dataflow;
using System.Xml.Linq;

namespace Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //******************************************************************//

            /*
            Console.Write("Hello World"); // To write a ("string")
            Console.WriteLine('d'); // To write a ('character') and start in a new line after it
            Console.WriteLine(2.4); // To write a (number) and start in a new line after it
            Console.WriteLine(true); // To write a (boolean) and start in a new line after it
            Console.WriteLine("Your age is: " + 18); // to combine many things in a sentence (first object +second object +...)
            */

            //******************************************************************//

            /*
            string x = "You go"; // To store a variable: type name = value (based on the type);
            char X = 't'; int y = 3; bool z = false; // You can write in one line, but after each sentence put semicolon (;)
            Console.Write(x); Console.WriteLine(X); Console.WriteLine(y); Console.WriteLine(z);
            // ^Note^ x (lower case) variable is not the same as X (upper case)

            //* When writing a variable you must avoid:
            //* 1) Starting with number like (1stPlace)
            //* 2) Putting white space between variable characters like (The age)
            //* 3) Using stored methods in the language like (int), but you can put (iNt) ** change some of it to upper case
            //* 4) Special characters like (?.,!:...) except underscore ( _ )

            string a = "Hi ", b = "Mohamed", c, d; // You can store many variables in one line with or without values
            c = "Is your age ";
            d = "18?";
            Console.Write(a); Console.WriteLine(b); Console.Write(c); Console.WriteLine(d);

            const int sta = 17; // A constant variable must take a value in the same line and can't be changed:
            Console.WriteLine(sta); //  const tybe name = value;

            double dou = 4.8;
            int con = Convert.ToInt32(dou); // To convert from a type to another:
            Console.WriteLine(dou.GetType()); // type NewVariableName = Convert.ToType(targeted variable name)
            Console.WriteLine(con.GetType()); // To get the type of a variable: Console.WriteLine(name.GetType());
            */

            //******************************************************************//

            /*
            Console.Write("What's Your name? ");
            string name = Console.ReadLine(); // To get an string input from user: string name = Console.ReadLine(); 

            Console.Write("What's your age? ");
            int age = int.Parse(Console.ReadLine()); // To get any other input type:
                                                     // type name = type.Parse(Console.ReadLine());
            Console.WriteLine($"Wow! {name} you are {age} years old! "); // To combine string with variable:
                                                                   // Console.WriteLine($"string {variable}");
            */

            //******************************************************************//

            /*
            double add = 4d + 2d;
            double sub = 4d - 2d;
            double multi = 4d * 2d;
            double division = 3d / 2d; // Note that if we typed: double division = 3 / 2; it will result 1 not 1.5
            double remain = 7d % 2d;

            Console.WriteLine("The addition is: " + add);
            Console.WriteLine("The subtraction is: " + sub);
            Console.WriteLine("The multiplication is: " + multi);
            Console.WriteLine("The division is: " + division);
            Console.WriteLine("The remainder is: " + remain);
            */

            //******************************************************************//

            /*
            int x = 2;
            int y;
            y = x++; // Store x's value in y then increase x's value by 1
            Console.WriteLine(y + $" now x = {x}");
            y = ++x; // Increase x's value by 1 then Store x's value in y
            Console.WriteLine(y + $" now x = {x}");

            y = x--; // Store x's value in y then decrease x's value by 1
            Console.WriteLine(y + $" now x = {x}");
            y = --x; // Decrease x's value by 1 then Store x's value in y
            Console.WriteLine(y + $" now x = {x}");
            /*
            Console.WriteLine(x += 4); // increase the variable by 4
            Console.WriteLine(x -= 4); // Decrease the variable by 4
            Console.WriteLine(x *= 4); // Multiply the variable by 4
            Console.WriteLine(x /= 4); // Divide the variable by 4
            Console.WriteLine(x %= 4); // Divide the variable by 4 then write the remainder
            // Let's play :)
            Console.WriteLine(x +=+ 4); // The same as Console.WriteLine(x += 4); 
            Console.WriteLine(x +=- 4); // The same as Console.WriteLine(x -= 4);
            */

            //******************************************************************//

            /*
            double power = Math.Pow(4, 2);
            Console.WriteLine("The power of 4 by 2 is: " + power);

            double SquareRoot = Math.Sqrt(4);
            Console.WriteLine("The SquareRoot of 4 is: " + SquareRoot);

            double absolute = Math.Abs(-4);
            Console.WriteLine("The absolute value of -4 is: " + absolute);

            double round = Math.Round(4.13); // rounds the number to the nearest non-decimal number
            Console.WriteLine("The round value of 4.13 is: " + round);

            double ceiling = Math.Ceiling(4.13); // rounds the number to the nearest bigger non-decimal number
            Console.WriteLine("The ceiling value of 4.13 is: " + ceiling);

            double floor = Math.Floor(4.13); // rounds the number to the nearest smaller non-decimal number
            Console.WriteLine("The floor value of 4.13 is: " + floor);

            double max = Math.Max(2, 4);
            Console.WriteLine("The max value of 2 and 4 is: " + max);

            double min = Math.Min(2, 4);
            Console.WriteLine("The min value of 2 and 4 is: " + min);
            */

            //******************************************************************//

            /*
            Random random = new Random(); // set a variable that has random non-decimal values: Random name = new Random();
            int num = random.Next(1, 6); // store the random variable in another variable that has range of non-decimal numbers
            // here in: int num = random.Next(1, 6); the range is between 1 and 5 {not} between 1 and 6
            Console.WriteLine(num); // int name = randomVariableName.Next(least number , the number that follows the biggest one);

            double dou = random.NextDouble(); // store the random variable in another variable that has range of decimal numbers
            Console.WriteLine(dou); // double name = randomVariableName.NextDouble(); ^note^ that the range is between 0 and 1

            double numOperations = random.NextDouble() + 100; // we can do any operation on them in the same line
            Console.WriteLine(numOperations);

            double douOperations = random.NextDouble() * 100;
            Console.WriteLine(douOperations);
            */

            //******************************************************************//

            /* // string methods
            string UserName = "Mohamed Gamal";
            string PhoneNumber = "123-456-789";

            UserName = UserName.ToUpper(); // capitalize all variable characters
            Console.WriteLine(UserName);

            UserName = UserName.ToLower(); // lower all variable characters
            Console.WriteLine(UserName);

            PhoneNumber = PhoneNumber.Replace("-", "."); // replace a character with another one
            Console.WriteLine(PhoneNumber); // name.Replace("replace this" , "with this")

            Console.Write("Tell me your name: ");
            string name2 = Console.ReadLine().ToUpper(); // you can do string methods too on inputs in same line
            Console.WriteLine(name2);

            // insert one or more characters at a chosen place in a variable
            Console.WriteLine(UserName); // name.Insert(place , "what to add");

            Console.WriteLine(UserName.Length); // to write the length of characters in a variable

            string first_crop = UserName.Substring(0 , 8); // to crop one or more characters from a string
            Console.WriteLine(first_crop); // name.Substring(place to start from , next place to the place to end at);
            */

            //******************************************************************//

            /*
            Console.Write("Write \"HI\" plz: ");
            string x = Console.ReadLine().ToUpper();

            while (x != "HI") 
            {
                Console.WriteLine("Write \"HI\" and don't cheat :(");
                x = Console.ReadLine().ToUpper();
            }
            Console.WriteLine("Thanks, have a nice day :)");
            */

            //******************************************************************//

            /*
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }
            */

            //******************************************************************//

            /* // To define a variable without the need to define its type
            var v = "Hi";
            var w = 'N';
            var x = 18.4;
            var y = 15;
            var z = true;
            Console.WriteLine(x > y);    //Returns false.
            Console.WriteLine(y > x);    //Returns true.
            */

            //******************************************************************//

            /*
            int x = 8;
            Console.WriteLine("x = {0}", x);
            // The same as:
            int x = 8;
            Console.WriteLine("x = " + x);
            // The same as:
            int x = 8;
            Console.WriteLine($"x = {x}");
            */

            //******************************************************************//

            /*
            double x = 5;
            int y = Convert.ToInt32(x);
            // The same as:
            double x = 5;
            int y = (Int32)x;
            */

            //******************************************************************//

            /* // String Methods
            string x = "Hello, MJ";
            Console.WriteLine("The variable length is: " + x.Length);
            Console.WriteLine("The variable in upper-case is: " + x.ToUpper());
            Console.WriteLine("The variable in lower-case is: " + x.ToLower());
            */

            //******************************************************************//

            /* // Get the type of a variable
            int x = 0;
            Console.WriteLine("The variable type is: " + x.GetType());
            */

            //******************************************************************//

            /* // String concatenation
            string x = "My name is ";
            string y = "MJ";
            string fullName = x + y;
            Console.WriteLine(fullName);
            // The same as:
            string x = "My name is ";
            string y = "MJ";
            string fullName = string.Concat(x, y);
            Console.WriteLine(fullName);
            */

            //******************************************************************//

            /* // Access string
            string myString = "Hello";
            Console.WriteLine(myString[0]); // To write the character by typing its place
            Console.WriteLine(myString.IndexOf("l")); // To write the first index occurrence of a specified character

            string name = "John Doe";
            // Location of the letter D
            int charPos = name.IndexOf("D");
            // Get last name
            string lastName = name.Substring(charPos); // Gets the character in the string and creates a substring from it to the end of the string variable
            // Print the result
            Console.WriteLine(lastName);
            */

            //******************************************************************//

            /* // foreach loop
            string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
            foreach (string i in cars)
            {
                Console.WriteLine(i);
            }
            */

            //******************************************************************//

            /* // Access elements in an array
            string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
            Console.WriteLine(cars[0]);
            // Outputs Volvo
            */

            //******************************************************************//

            /* // Declaring arrays ways
            // Create an array of four elements, and add values later
            string[] cars = new string[4];

            // Create an array of four elements and add values right away 
            string[] cars = new string[4] { "Volvo", "BMW", "Ford", "Mazda" };

            // Create an array of four elements without specifying the size 
            string[] cars = new string[] { "Volvo", "BMW", "Ford", "Mazda" };

            // Create an array of four elements, omitting the new keyword, and without specifying the size
            string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
            */

            //******************************************************************//

            /* // Getting array length
            string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
            Console.WriteLine(cars.Length); // get the array length
            */

            //******************************************************************//

            /* // How to replace object in array to another
            string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
            cars[0] = "Opel";
            Console.WriteLine(cars[0]);
            */

            //******************************************************************//

            /* // Array methods
            int[] myNumbers = { 5, 1, 8, 9 };
            Console.WriteLine(myNumbers.Max());  // returns the largest value
            Console.WriteLine(myNumbers.Min());  // returns the smallest value
            Console.WriteLine(myNumbers.Sum());  // returns the sum of elements

            Array.Sort(myNumbers); // to sort the elements in an array alphabetically 
            foreach (int i in myNumbers)
            {
                Console.WriteLine(i);
            }

            int x = Array.IndexOf(myNumbers, 8); // The same as when with string variable
            Console.WriteLine(x);
            */

            //******************************************************************//

            /* // Methods
            Console.Write("Tell me your name plz: ");
            string name = Console.ReadLine();
            Console.Write("Tell me your age plz: ");
            int age = int.Parse(Console.ReadLine());

            HappyBirthday(name, age); // To call a method: method_name();
            // To pass the variables values to the method according to the place that the variable is written in: method_name(variables_names);
            */

            //******************************************************************//

            /* return function
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.WriteLine("{0} * {1} = {2}", num1, num2, multiply(num1, num2)); 
            */

            //******************************************************************//

            /* // Methods overloading
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());
            Console.Write("Enter third number: ");
            double num3 = double.Parse(Console.ReadLine());

            multiply(num1, num2, num3);
            */

            //******************************************************************//

            /* // params keyword
            double total = checkOut(5, 8, 9, 10, 55, 88, 98);
            Console.WriteLine("The total price is: {0}", total);
            */

            //******************************************************************//

            /* // Declaring 2D Multidimensional array
            string[,] cars = 
            {
                {"Mustang [0 , 0]", "F-150 [0 , 1]", "Explorer [0 , 2]"},
                {"Corvette [1 , 0]", "Camaro [1 , 1]", "Silverado [1 , 2]"},
                { "Corolla [2 , 0]", "Camry [2 , 1]", "Rav4 [2 , 2]" }
            };

            Console.WriteLine(cars[0 , 1]); // to display an element in the array
            foreach (string car in cars) // to display all the elements in the array
            {
                Console.WriteLine(car);
            }

            for (int i = 0; i < cars.GetLength(0); i++)
            {
                for (int j = 0; j < cars.GetLength(1); j++)
                {
                    Console.Write(cars[i , j]);
                }
                Console.WriteLine();
            }
            */

            //******************************************************************//

            /* // Declaring 3D Multidimensional Array
            int[,,] threeDArray = new int[2, 3, 4]
            {
                {
                    { 1, 2, 3, 4 },
                    { 5, 6, 7, 8 },
                    { 9, 10, 11, 12 }
                },
                {
                    { 13, 14, 15, 16 },
                    { 17, 18, 19, 20 },
                    { 21, 22, 23, 24 }
                }
            };
            */

            //******************************************************************//

            /* // Declaring simple Jagged Array
            int[][] jagged = new int[2][]
            {
                new int[] { 1, 2 },
                new int[] { 4, 5 }
            };
            Console.WriteLine(jagged[0][0]);
            */

            //******************************************************************//

            /* // Declaring 2D multidimensional Jagged Array
            int[][,] jagged2D = new int[2][,]
            {
                new int[,] { { 1, 2 }, { 5, 8 } },
                new int[,] { { 3, 4 }, { 6, 7 } }
            };
            Console.WriteLine(jagged2D[0][0, 1]);
            */

            //******************************************************************//

            /* // Declaring a simple jagged array of other jagged arrays
            int[][][] JaggedOfJagged = new int[2][][]
            {
                new int[2][]
                {
                    new int[] { 2, 3 },
                    new int[] { 4, 5 },
                },
                new int[2][]
                {
                    new int[] { 6, 7 },
                    new int[] { 8, 9 },
                }
            };
            Console.WriteLine(JaggedOfJagged[0][1][0]);
            */

            //******************************************************************//

            

            //******************************************************************//



            //******************************************************************//



            //******************************************************************//



            //******************************************************************//



            //******************************************************************//



            //******************************************************************//



            //******************************************************************//

            //******************************************************************//
            //******************************************************************//
            //******************************************************************//

            //******************************************************************//
            //******************************************************************//
            //******************************************************************//
            //******************************************************************//
            //******************************************************************//
            //******************************************************************//
            //******************************************************************//
            //******************************************************************//
            //******************************************************************//











            Console.ReadKey(); // not obligate, but it makes the code run faster


        }

        static void HappyBirthday(string BirthdayBoy, int YearsOld) // to call the passed variables {Not necessary to be the same names # The importance is in the place}
        {
            Console.WriteLine("Happy Birthday to you!");
            Console.WriteLine("Happy Birthday to you dear {0}!", BirthdayBoy);
            Console.WriteLine("You have now {0} years old!", YearsOld);
            Console.WriteLine("Happy Birthday to you!");
            Console.WriteLine("My best wishes to you!");
        }

        static double multiply(double num1, double num2) // To return the result: return + varible |OR| operation
        {                                                // {We must type instead of "void" the data type of what "return" will show}
            return num1 * num2;
            // |OR|:
            // result = num1 * num2;
            // return result;
        }

        static double multiply(double num1, double num2, double num3) // This is called methods overloading:
        {                                                            // by setting the same name of another method and editing the parameters
            return num1 * num2 * num3;
        }

        static double checkOut(params double[] prices) // To do overloading in one step without repeating it
        {
            double total = 0;
            foreach (double item in prices)
            {
                total += item;
            }
            return total;
        }
    }
}
