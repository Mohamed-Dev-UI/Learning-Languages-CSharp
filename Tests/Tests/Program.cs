using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using System.Linq;

namespace Tests
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* // conversation
            Console.Write("What's your name? ");
            string name = Console.ReadLine();
            Console.Write("What's your age? ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Hello " + name + ",\nYou are " + age + " years old!\nThat means you are a teen right?");
            string answer = Console.ReadLine();
            Console.WriteLine("OK, thanks for this honorable conversation :)");
            */

            //***********************************************************************************************************

            /* // calculator
            Console.WriteLine("Hello to the calculator program, please write here 1st num then the operator then 2nd number:");
            Console.Write("First number: ");
            double num1 = int.Parse(Console.ReadLine());
            Console.Write("Operator: ");
            char Operator = char.Parse(Console.ReadLine());
            Console.Write("Second number: ");
            double num2 = int.Parse(Console.ReadLine());
            if (Operator == '+') 
            {
                Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            }
            else if (Operator == '-')
            {
                Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            }
            else if (Operator == '*')
            {
                Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
            }
            else if (Operator == '/')
            {
                Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
            }
            else if (Operator == '%')
            {
                Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
            }
            else
            {
                Console.WriteLine("Math Error :(");
            }
            */

            //***********************************************************************************************************

            /* // guess game
            Console.WriteLine("Welcome to the guess game!");
            Console.WriteLine("Tell me the range then tell me an answer and I will tell you if it's true or not");
            Console.Write("\nstart from: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("end at: ");
            int end = int.Parse(Console.ReadLine());


            Random random = new Random();
            if (start < end)
            {
                Console.WriteLine($"\nThe guess will be from {start} to {end} as also they are included ");
                int igues = random.Next(start, end + 1);
                string guess = Convert.ToString(igues);
                Console.WriteLine("\nLet's cheat :}\nThe number is: " + guess);

                Console.Write("\nWhat's your answer? ");
                string ans = Console.ReadLine();

                string result = ans == guess ? "You are right :)" : "Sorry you didn't get the right answer :(";
                Console.Write(result);
            }
            else if (end < start)
            {
                Console.WriteLine($"\nThe guess will be from {end} to {start} as also they are included ");
                int igues = random.Next(end, start + 1);
                string guess = Convert.ToString(igues);
                Console.WriteLine("\nLet's cheat :}\nThe number is: " + guess);

                Console.Write("\nWhat's your answer? ");
                string ans = Console.ReadLine();

                string result = ans == guess ? "You are right :)" : "Sorry you didn't get the right answer :(";
                Console.Write(result);
            }
            else
            {
                Console.WriteLine("Sorry, game has broken :(");
            }
            */

            //***********************************************************************************************************

            /* // hypotenuse
            Console.WriteLine("Welcome to the hypotenuse calculator!");
            Console.Write("\nEnter \"a\" plz: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Enter \"b\" plz: ");
            double b = double.Parse(Console.ReadLine());

            double pow1 = Math.Pow(a, 2);
            double pow2 = Math.Pow(b, 2);
            double addition = pow1 + pow2;
            double c = Math.Sqrt(addition);

            Console.WriteLine("\nThe hypotenuse = " + c);
            */

            //***********************************************************************************************************

            /* // job application
            Console.WriteLine("Welcome to our hiring service!");
            Console.Write("Enter your (age) so we can decide if you are suitable for the job: ");
            int age = int.Parse(Console.ReadLine());

            if (age >= 18 && age < 60)
            {
                Console.WriteLine("Do you have a certificate? {insert the certificate college name or leave it blank}");
                string certificate = Console.ReadLine();
                if (certificate != string.Empty)
                {
                    Console.WriteLine("We will consider your application.");
                }
                else
                {
                    Console.WriteLine("Sorry we can't afford having a non-educated person in our team :(");
                }
            }
            else
            {
                if (age >= 60)
                {
                    Console.WriteLine("Sorry but you are too old!");
                }
                else
                {
                    Console.WriteLine("Sorry but you are too young!");
                }
            }
            */

            //***********************************************************************************************************

            /* // Switch() function
            Console.Write("Type a day: ");
            string day = Console.ReadLine();
            string lowday = day.ToLower();

            switch (lowday)
            {
                case "saturday":
                    Console.WriteLine("It's Saturday!");
                    break;
                case "sunday":
                    Console.WriteLine("It's Sunday!");
                    break;
                case "monday":
                    Console.WriteLine("It's Monday!");
                    break;
                case "tuesday":
                    Console.WriteLine("It's Tuesday!");
                    break;
                case "wednesday":
                    Console.WriteLine("It's Wednesday!");
                    break;
                case "thursday":
                    Console.WriteLine("It's Thursday!");
                    break;
                case "friday":
                    Console.WriteLine("It's Friday!");
                    break;
                default:
                    Console.WriteLine($"{day} is not a day");
                    break;
            }
            */

            //***********************************************************************************************************

            /* // temprature
            Console.WriteLine("What's the temperature today?\nTemp: ");
            int temp = Convert.ToSByte(Console.ReadLine());

            if (temp > 10 && temp < 30) 
            {
                Console.WriteLine("Have a nice day :)");
            }
            else
            {
                Console.WriteLine("Stay at home!!!");
            }
            */

            //***********************************************************************************************************

            /* // badland game
            Console.WriteLine("Welcome to badland!");
            Console.WriteLine("Enter your name, age and phone number or you will never go away :l");
            string name = "";
            string age = "";
            string num = "";

            while (name == string.Empty || age == string.Empty || num == string.Empty) 
            {
                Console.Write("Name: ");
                name = Console.ReadLine();
                Console.Write("Age: ");
                age = Console.ReadLine();
                Console.Write("Phone number: ");
                num = Console.ReadLine();

                if (name == string.Empty || age == string.Empty || num == string.Empty)
                {
                    Console.WriteLine("You will never escape without typing them ALL! :l");
                }
            }
            Console.WriteLine("Thanks, your information are:");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Phone number: " + num);
            */

            //***********************************************************************************************************

            /* // birthday app
            Console.WriteLine("Can you tell me your name and your birhdate?");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Birth Date: ");
            string birth = Console.ReadLine();
            Console.WriteLine($"Wow {name}, your birthday is {birth}! so...");
            for (int i = 10; i > 0; i--)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine($"Happy birthday {name} :)");
            */

            //***********************************************************************************************************

            /* // multiplication app
            Console.WriteLine("Welcome to the multiplication app!");
            Console.WriteLine("Tell me the rows, columns and the symbol and get the surprise!");
            Console.WriteLine("Symbol: ");
            char symbol = Convert.ToChar(Console.ReadLine());

            Console.Write("Rows: ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("Columns: ");
            int columns = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
            */

            //***********************************************************************************************************

            /* // guess game v2
            Console.WriteLine("Welcome to the guess game!");
            Console.WriteLine("Tell me the range then tell me an answer and I will tell you if it's true or not");
            int start,end;

            Random random = new Random();
            string cont = "";
            int guess_num = 0;
            string playagain = "";

            while (playagain == "" && cont == "")
            {
                Console.WriteLine("\n___________________________________________\n".Replace("_" , "*"));
                Console.Write("start from: ");
                start = int.Parse(Console.ReadLine());
                Console.Write("end at: ");
                end = int.Parse(Console.ReadLine());

                if (start < end)
                {

                    Console.WriteLine($"\nThe guess will be from {start} to {end} as also they are included ");
                    int guess = random.Next(start, end + 1);
                    Console.Write("Your answer: ");
                    int ans = int.Parse(Console.ReadLine());
                    // Console.WriteLine("\nLet's cheat, the number is: " + guess); // cheat

                    while (ans != guess && cont == "")
                    {
                        if (ans > guess)
                        {
                            guess_num = guess_num + 1;
                            Console.WriteLine("___________________________________________");
                            Console.WriteLine("\nWrong answer!");
                            Console.WriteLine("\n*Hint* Your answer is bigger than the number!");
                            Console.Write("\nContinue? {Yes? [Press \"enter\"] / No} ");
                            cont = Console.ReadLine().ToLower();
                            if (cont == "")
                            {
                                Console.WriteLine("\nOK try again;");
                                Console.Write("\nYour answer: ");
                                ans = int.Parse(Console.ReadLine());
                            }
                        }
                        else if (ans < guess)
                        {
                            guess_num = guess_num + 1;
                            Console.WriteLine("___________________________________________");
                            Console.WriteLine("\nWrong answer!");
                            Console.WriteLine("\n*Hint* Your answer is less than the number!");
                            Console.Write("\nContinue? {Yes? [Press \"enter\"] / No} ");
                            cont = Console.ReadLine().ToLower();
                            if (cont == "")
                            {
                                Console.WriteLine("\nOK try again;");
                                Console.Write("\nYour answer: ");
                                ans = int.Parse(Console.ReadLine());
                            }
                        }
                    }
                    if (ans == guess)
                    {
                        Console.WriteLine("\nCongratulations your answer is right!");
                        Console.WriteLine("The number of guesses you took: " + guess_num);
                        Console.Write("\nPlay again? {Yes? [Press \"enter\"] / No} ");
                        playagain = Console.ReadLine().ToLower();
                    }

                }

                else if (end < start)
                {
                    Console.WriteLine($"\nThe guess will be from {end} to {start} as also they are included ");
                    int guess = random.Next(end, start + 1);
                    Console.Write("Your answer: ");
                    int ans = int.Parse(Console.ReadLine());
                    // Console.WriteLine("\nLet's cheat, the number is: " + guess); // cheat

                    while (ans != guess && cont == "")
                    {

                        if (ans > guess)
                        {
                            guess_num = guess_num + 1;
                            Console.WriteLine("___________________________________________");
                            Console.WriteLine("\nWrong answer!");
                            Console.WriteLine("\n*Hint* Your answer is bigger than the number!");
                            Console.Write("\nContinue? {Yes? [Press \"enter\"] / No} ");
                            cont = Console.ReadLine().ToLower();
                            if (cont == "")
                            {
                                Console.WriteLine("\nOK try again;");
                                Console.Write("Your answer: ");
                                ans = int.Parse(Console.ReadLine());
                            }
                        }
                        else if (ans < guess)
                        {
                            guess_num = guess_num + 1;
                            Console.WriteLine("___________________________________________");
                            Console.WriteLine("\nWrong answer!");
                            Console.WriteLine("\n*Hint* Your answer is less than the number!");
                            Console.Write("\nContinue? {Yes? [Press \"enter\"] / No} ");
                            cont = Console.ReadLine().ToLower();
                            if (cont == "")
                            {
                                Console.WriteLine("\nOK try again;");
                                Console.Write("Your answer: ");
                                ans = int.Parse(Console.ReadLine());
                            }
                        }
                    }
                    if (ans == guess)
                    {
                        Console.WriteLine("\nCongratulations your answer is right!");
                        Console.WriteLine("The number of guesses you took: " + guess_num);
                        Console.Write("\nPlay again? {Yes? [Press \"enter\"] / No} ");
                        playagain = Console.ReadLine().ToLower();
                    }
                }
                else
                {
                    Console.WriteLine("Game was corrupted");
                    Console.Write("\nStart the game again? {Yes? [Press \"enter\"] / No} ");
                    playagain = Console.ReadLine().ToLower();
                }
            }

            Console.WriteLine("\nOK, good bye! :(");
            */

            //***********************************************************************************************************

            /* // scissors and rocks war game
            String PlayAgain = "";
            do
            {
                Console.WriteLine("Welcome to the scissors and rocks war game!");
                Console.Write("What's your character? {Rock}...{Scissors}...{Paper}: ");
                String character = Console.ReadLine().ToLower();

                string enemy = "";
                Random random = new Random();

                switch (random.Next(0, 3))
                {
                    case 0:
                        enemy = "rock";
                        break;
                    case 1:
                        enemy = "scissors";
                        break;
                    case 2:
                        enemy = "paper";
                        break;
                }

                Console.WriteLine($"\nYou chose: {character}");

                switch (character)
                {
                    case "rock":
                        Console.WriteLine($"Computer chose: {enemy}\n");
                        if (enemy == "scissors")
                        {
                            Console.WriteLine("You won! :)");
                        }
                        else if (enemy == "paper")
                        {
                            Console.WriteLine("You lose! :(");
                        }
                        break;
                    case "scissors":
                        Console.WriteLine($"Computer chose: {enemy}\n");
                        if (enemy == "paper")
                        {
                            Console.WriteLine("You won! :)");
                        }
                        else if (enemy == "rock")
                        {
                            Console.WriteLine("You lose! :(");
                        }
                        break;
                    case "paper":
                        Console.WriteLine($"Computer chose: {enemy}\n");
                        if (enemy == "rock")
                        {
                            Console.WriteLine("You won! :)");
                        }
                        else if (enemy == "scissors")
                        {
                            Console.WriteLine("You lose! :(");
                        }
                        break;
                }

                if (character == enemy)
                {
                    Console.WriteLine("Draw!");
                }
                else if (character != "rock" && character != "scissors" && character != "paper")
                {
                    Console.WriteLine($"[{character}] is not available! :(");
                }
                Console.WriteLine("\nContinue? {Press [enter] = Yes , Type [No] = No}");
            } while (Console.ReadLine() == "");

            Console.WriteLine("\nBye!");
            */

            //***********************************************************************************************************

            /* // decimal-binary converter
            Console.WriteLine("Welcome to the decimal <-> binary conversion machine!");
            Console.Write("Type the binary number: ");
            string num = Console.ReadLine();

            int size = Convert.ToInt16(num.Length);
            int pow, box, multi, total = 0;

            for (int i = 0; i < size; i++)
            {
                pow = (int)Math.Pow(2, i);
                box = Convert.ToInt16(num[size - i]);
                multi = pow * box;
                total = multi += multi;
            }

            Console.WriteLine($"The decimal number of the binary number {{num}} is: {total}");
            */

            //***********************************************************************************************************

            /* // calculator v2
            Console.WriteLine("Welcome to the calculator!");
            Console.WriteLine("Enter the numbers here");
            Console.Write("First number: ");
            double first = double.Parse(Console.ReadLine());
            Console.Write("Second number: ");
            double second = double.Parse(Console.ReadLine());
            Console.WriteLine("\nOperators shortcuts:\n\n\t+ : addition\n\t- : subtraction\n\t* : multiplication" +
                "\n\t/ : division\n\t^ : power\n\t% : remainder\n");
            Console.Write("Operator: ");
            char ope = char.Parse(Console.ReadLine());

            switch (ope)
            {
                case '+':
                    Console.WriteLine($"\nAddition: {first} + {second} = {first + second}");
                    break;
                case '-':
                    Console.WriteLine($"\nSubtraction: {first} - {second} = {first - second}");
                    break;
                case '*':
                    Console.WriteLine($"\nMultiplication: {first} * {second} = {first * second}");
                    break;
                case '/':
                    Console.WriteLine($"\nDivision: {first} / {second} = {first / second}");
                    break;
                case '^':
                    Console.WriteLine($"\nPower: {first} ^ {second} = {Math.Pow(first, second)}");
                    break;
                case '%':
                    Console.WriteLine($"\nRemainder: {first} % {second} = {first % second}");
                    break;
                default:
                    Console.WriteLine("\nMath error!");
                    break;
            }
            */

            //***********************************************************************************************************

            /* // calculator v3
            bool cont = true;
            double result = 0;
            double num = 0;
            String ans = "0";
            
            Console.WriteLine("______________\n");
            Console.WriteLine("Calculator app");
            Console.WriteLine("______________");

            if (result == 0 && cont)
            {
                Console.WriteLine("Enter the number then the operator");
                Console.Write("Number: ");
                num = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nOperators codex:\n");
            String[] codex = { "\t+ : Addition\n" , "\t- : Subtraction\n" , "\t* : Multiplication\n" , "\t/ : Division\n" , "\t^ : Power\n" , "\t% : Remainder\n" };
            for (int i = 0; i < codex.Length; i++)
            {
                Console.WriteLine(codex[i]);
            }
            
            Console.Write("Operator: ");
            char ope = char.Parse(Console.ReadLine());

            
            switch (ope)
            {
                case '+':
                    Console.Write("Number: ");
                    double num2 = double.Parse(Console.ReadLine());
                    result = num + num2;
                    while (ans != "" && ans != "=")
                    {
                        Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                        ans = Console.ReadLine();
                        if (ans == "")
                        {
                            Console.Write("Operator: ");
                            ope = char.Parse(Console.ReadLine());
                        }
                        else if (ans == "=")
                        {
                            cont = false;
                        }
                    }
                    ans = "0";
                    break;
                case '-':
                    Console.Write("Number: ");
                    num2 = double.Parse(Console.ReadLine());
                    result = num - num2;
                    while (ans != "" && ans != "=")
                    {
                        Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                        ans = Console.ReadLine();
                        if (ans == "")
                        {
                            Console.Write("Operator: ");
                            ope = char.Parse(Console.ReadLine());
                        }
                        else if (ans == "=")
                        {
                            cont = false;
                        }
                    }
                    ans = "0";
                    break;
                case '*':
                    Console.Write("Number: ");
                    num2 = double.Parse(Console.ReadLine());
                    result = num * num2;
                    while (ans != "" && ans != "=")
                    {
                        Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                        ans = Console.ReadLine();
                        if (ans == "")
                        {
                            Console.Write("Operator: ");
                            ope = char.Parse(Console.ReadLine());
                        }
                        else if (ans == "=")
                        {
                            cont = false;
                        }
                    }
                    ans = "0";
                    break;
                case '/':
                    Console.Write("Number: ");
                    num2 = double.Parse(Console.ReadLine());
                    result = num / num2;
                    while (ans != "" && ans != "=")
                    {
                        Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                        ans = Console.ReadLine();
                        if (ans == "")
                        {
                            Console.Write("Operator: ");
                            ope = char.Parse(Console.ReadLine());
                        }
                        else if (ans == "=")
                        {
                            cont = false;
                        }
                    }
                    ans = "0";
                    break;
                case '^':
                    Console.Write("Number: ");
                    num2 = double.Parse(Console.ReadLine());
                    result = Math.Pow(num , num2);
                    while (ans != "" && ans != "=")
                    {
                        Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                        ans = Console.ReadLine();
                        if (ans == "")
                        {
                            Console.Write("Operator: ");
                            ope = char.Parse(Console.ReadLine());
                        }
                        else if (ans == "=")
                        {
                            cont = false;
                        }
                    }
                    ans = "0";
                    break;
                case '%':
                    Console.Write("Number: ");
                    num2 = double.Parse(Console.ReadLine());
                    result = num % num2;
                    while (ans != "" && ans != "=")
                    {
                        Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                        ans = Console.ReadLine();
                        if (ans == "")
                        {
                            Console.Write("Operator: ");
                            ope = char.Parse(Console.ReadLine());
                        }
                        else if (ans == "=")
                        {
                            cont = false;
                        }
                    }
                    ans = "0";
                    break;
                default:
                    cont = false;
                    Console.WriteLine("Math error!");
                    break;
            }

            while (cont)
            {
                switch (ope)
                {
                    case '+':
                        Console.Write("Number: ");
                        num = double.Parse(Console.ReadLine());
                        result = result + num;
                        while (ans != "" && ans != "=")
                        {
                            Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                            ans = Console.ReadLine();
                            if (ans == "")
                            {
                                Console.Write("Operator: ");
                                ope = char.Parse(Console.ReadLine());
                            }
                            else if (ans == "=")
                            {
                                cont = false;
                            }
                        }
                        ans = "0";
                        break;
                    case '-':
                        Console.Write("Number: ");
                        num = double.Parse(Console.ReadLine());
                        result = result - num;
                        while (ans != "" && ans != "=")
                        {
                            Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                            ans = Console.ReadLine();
                            if (ans == "")
                            {
                                Console.Write("Operator: ");
                                ope = char.Parse(Console.ReadLine());
                            }
                            else if (ans == "=")
                            {
                                cont = false;
                            }
                        }
                        ans = "0";
                        break;
                    case '*':
                        Console.Write("Number: ");
                        num = double.Parse(Console.ReadLine());
                        result = result * num;
                        while (ans != "" && ans != "=")
                        {
                            Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                            ans = Console.ReadLine();
                            if (ans == "")
                            {
                                Console.Write("Operator: ");
                                ope = char.Parse(Console.ReadLine());
                            }
                            else if (ans == "=")
                            {
                                cont = false;
                            }
                        }
                        ans = "0";
                        break;
                    case '/':
                        Console.Write("Number: ");
                        num = double.Parse(Console.ReadLine());
                        result = result / num;
                        while (ans != "" && ans != "=")
                        {
                            Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                            ans = Console.ReadLine();
                            if (ans == "")
                            {
                                Console.Write("Operator: ");
                                ope = char.Parse(Console.ReadLine());
                            }
                            else if (ans == "=")
                            {
                                cont = false;
                            }
                        }
                        ans = "0";
                        break;
                    case '^':
                        Console.Write("Number: ");
                        num = double.Parse(Console.ReadLine());
                        result = Math.Pow(result, num);
                        break;
                    case '%':
                        Console.Write("Number: ");
                        num = double.Parse(Console.ReadLine());
                        result = result % num;
                        while (ans != "" && ans != "=")
                        {
                            Console.WriteLine("Show the result now or continue? { = : Result , [enter] : Continue");
                            ans = Console.ReadLine();
                            if (ans == "")
                            {
                                Console.Write("Operator: ");
                                ope = char.Parse(Console.ReadLine());
                            }
                            else if (ans == "=")
                            {
                                cont = false;
                            }
                        }
                        ans = "0";
                        break;
                    default:
                        cont = false;
                        Console.WriteLine("Math error!");
                        break;
                }
            }
           
            Console.WriteLine($"Final result = {result}");
           
            */

            //***********************************************************************************************************

            /* // Grocery app
            Console.WriteLine("Welcome to the grocery app!");
            Console.WriteLine("How many objects you have?");
            int num = int.Parse(Console.ReadLine());
            String[] objects = new String[num];

            if (num == 0) {Console.WriteLine("That number is not available!");}
            else if (num >= 1)
            {
                Console.Write("1st object: ");
                objects[0] = Console.ReadLine();
            }
            if (num >= 2)
            {
                Console.Write("2nd object: ");
                objects[1] = Console.ReadLine();
            }
            if (num >= 3)
            {
                Console.Write("3rd object: ");
                objects[2] = Console.ReadLine();
            }
            if (num >= 4)
            {
                for (int i = 3; i < num; i++)
                {
                Console.Write(i + 1 + "th object: ");
                objects[i] = Console.ReadLine();
                }
            }
            

            Console.WriteLine("See the objects? { [Enter] = Yes , N = No");
            String chose = Console.ReadLine();

            if (chose == "")
            {
                Console.WriteLine("The grocery is: ");
                for (int i = 0; i < num; i++)
                {
                    Console.WriteLine("\t" + objects[i]);
                }
            }
            else
            {
                Console.WriteLine("Bye!");
            }
            */

            //***********************************************************************************************************

            /* // draw a pattern v2
            Console.Write("Enter the height: ");
            int width = int.Parse(Console.ReadLine());
            int[] start = new int[width + 2];
            foreach (int st in start) { Console.Write("*"); }
            Console.WriteLine();
            // Roof
            double rows, cols, spaces;
            for (rows = 0; rows <= 0.5 * width; rows++)
            {
                // Indents
                for (spaces = rows; spaces > 0; spaces--)
                {
                    Console.Write(" ");
                }
                // Column start
                for (cols = rows - 0.5 * width; cols < 0; cols++)
                {
                    Console.Write("*");
                }
                // Center spaces
                Console.Write("  ");
                // Column end
                for (cols = rows - 0.5 * width; cols < 0; cols++)
                {
                    Console.Write("*");
                }
                // New line
                Console.WriteLine();
            }
            // Floor
            for (rows = 0; rows <= 0.5 * width; rows++)
            {
                // Indents
                for (spaces = rows - 0.5 * width; spaces < 0; spaces++)
                {
                    Console.Write(" ");
                }
                // Column start
                for (cols = rows; cols > 0; cols--)
                {
                    Console.Write("*");
                }
                // Center spaces
                Console.Write("  ");
                // Column end
                for (cols = rows; cols > 0; cols--)
                {
                    Console.Write("*");
                }
                // New line
                Console.WriteLine();
            }
            foreach (int st in start) { Console.Write("*"); }
            */

            //***********************************************************************************************************

            /* // Jump statements example
            int number;
            Console.Write("Please enter a number greater than 0: ");
            number = int.Parse(Console.ReadLine());
            while (number <= 0)
            {
                Console.Write("Please enter a number greater than 0: ");
                number = int.Parse(Console.ReadLine());
                if (number > 0)
                {
                    break;
                }
            }
            Console.WriteLine("Bye!");
            */

            //***********************************************************************************************************

            /* // multiplication table provider v1
            Console.WriteLine("Welcome to the multiplication table provider!");
            Console.Write("Enter the start number: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Enter the end number: ");
            int end = int.Parse(Console.ReadLine());

            for (int i = start; end >= i; i++)
            {
                for (int j = i; j <= 12; j++)
                {
                    Console.WriteLine("{0} * {1} = {2}", i, j, i * j);
                }
                Console.WriteLine("\n");
            }
            */

            //***********************************************************************************************************

            /* // multiplication table provider v2
            Console.WriteLine("Welcome to the multiplication table provider!");
            Console.Write("Enter the start number: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Enter the end number: ");
            int end = int.Parse(Console.ReadLine());

            if (start < end)
            {
                for (int i = start; i <= end; i++)
                {
                    Console.WriteLine("{0}'s multiplication table:\n*************************", i);
                    for (int j = 1; j <= 12; j++)
                    {
                        Console.WriteLine("{0} * {1} = {2}", i, j, i * j);
                    }
                    Console.WriteLine("\n");
                }
            }
            else if (end < start)
            {
                for (int i = end; i <= start; i++)
                {
                    Console.WriteLine("\n{0}'s multiplication table:\n*************************", i);
                    for (int j = 1; j <= 12; j++)
                    {
                        Console.WriteLine("{0} * {1} = {2}", i, j, i * j);
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("These are the same number!");
            }
            */

            //***********************************************************************************************************

            /* // draw a pattern_2
            Console.Write("Enter the height: ");
            int height = int.Parse(Console.ReadLine());

            int rows = 0;
            while (rows <= height)
            {
                int spaces = rows + -height;
                while (spaces < 0)
                {
                    Console.Write(" ");
                    spaces++;
                }

                int cols = (rows*2)-1;
                while (cols > 0)
                {
                    Console.Write("*");
                    cols--;
                }
                Console.WriteLine();
                rows++;
            }
            */

            //***********************************************************************************************************

            /* // grocery prices calculator
            Console.WriteLine("Grocery prices calculator");
            Console.WriteLine("**************************");

            string finish;
            double total = 0;

            do
            {
                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                total += price;

                Console.WriteLine("Finish? { = : Yes , [Enter] : No");
                finish = Console.ReadLine();
            } while(finish != "=");

            Console.WriteLine("Total price: " + total);
            */

            //***********************************************************************************************************

            /* // grocery app v2
            string end;
            string[] grocery;
            
            do
            {
                Console.WriteLine("****************");
                Console.WriteLine("* Grocery app *");
                Console.WriteLine("****************");

                Console.Write("Enter the number of objects you have: ");
                int num = int.Parse(Console.ReadLine());
                grocery = new string[num];
                for (int i = 0; i < gloccery.Length; i++)
                {
                    Console.Write("The object num " + (i + 1) + ": ");
                    grocery[i] = Console.ReadLine();
                }

                Console.Write("Edit before printing the grocery? press[Y]: ");
                end = Console.ReadLine().ToLower();
            } while (end == "y" || end == "yes" || end == "yeah");

            Console.WriteLine("\nGrocery objects: ");

            for (int i = 0; i < gloccery.Length; i++)
            {
                if (i == gloccery.Length - 1)
                {
                    Console.WriteLine(grocery[i] + " }");
                    break;
                }
                Console.Write("{ " + grocery[i] + " , ");
            }
            */

            //***********************************************************************************************************

            /* // perfect number checker
            string end;
            do
            {
                int result = 0;
                Console.WriteLine(" The perfect number checker ");
                Console.WriteLine("****************************");
                Console.Write("Number: ");
                int num = int.Parse(Console.ReadLine());

                for (int i = 1; i < num; i++)
                {
                    if ((num % i) == 0)
                    {
                        result += i;
                    }
                }

                if (result == num)
                {
                    Console.WriteLine("{ " + num + " is a perfect number }");
                }
                else
                {
                    Console.WriteLine("{ " + num + " is not a perfect number }");
                }

                Console.WriteLine("\nAgain?");
                Console.Write("if yes press [enter] , if no press [N]: ");
                end = Console.ReadLine().ToLower();
                Console.WriteLine("\n");
            } while (end != "n" || end != "no" || end != "nah");
            */

            //***********************************************************************************************************

            /*// two matrices of type single dimension sum
            int[] mat1 = { 1, 2, 3, 4, 5 };
            int[] mat2 = { 6, 7, 8, 9, 10 };
            int[] sum = new int[5];

            for (int i = 0; i < mat1.Length; i++)
            {
                sum[i] = mat1[i] + mat2[i];
            }

            Console.WriteLine(string.Join(", ", sum));*/

            //***********************************************************************************************************

            /*// two matrices of type two dimension sum
            int[,] matrix1 =
            {
                { 4 , 5 , 6 },
                { 1 , 2 , 3 }
            };
            int[,] matrix2 =
            {
                { 3 , 8 , 9 },
                { 4 , 9 , 10 }
            };
            int[,] sum = new int[2, 3];
            string result = "";

            for (int i = 0; i < matrix1.GetLength(0); i++) // Rows
            {
                for (int j = 0; j < matrix1.GetLength(1); j++) // Columns
                {
                    sum[i, j] = matrix1[i, j] + matrix2[i, j];
                    result += sum[i, j] + " ";
                }
            }

            Console.WriteLine(result.Trim());*/

            //***********************************************************************************************************

            /* // transpose matrix converter
            Console.WriteLine("Welcome to the transpose matrix converter!\n********************************************\n");
            Console.Write("Enter the number of rows: ");
            int rows = int.Parse(Console.ReadLine());
            Console.Write("Enter the number of columns: ");
            int columns = int.Parse(Console.ReadLine());

            int[,] matrix = new int[rows,columns];
            

            Console.WriteLine("\nInput matrix values per cell:");
            for(int i = 0;i < matrix.GetLength(0); i++)
            {
                for (int j = 0;j < matrix.GetLength(1); j++)
                {
                    Console.Write("\tCell number ({0} , {1}) value: ", i + 1 , j + 1);
                    int value = int.Parse(Console.ReadLine());
                    matrix[i, j] = value;
                }
            }

            Console.WriteLine("\nThe matrix:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                Console.Write("|" + "  ");
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + "  " + "|" + "  ");
                }
                Console.WriteLine();
            }

            int[,] newMatrix = new int[matrix.GetLength(1), matrix.GetLength(0)];

            Console.WriteLine("\nThe transpose matrix:");
            for (int i = 0; i < newMatrix.GetLength(0); i++)
            {
                Console.Write("|" + "  ");
                for (int j = 0; j < newMatrix.GetLength(1); j++)
                {
                    newMatrix[i, j] = matrix[j, i];
                    Console.Write(newMatrix[i, j] + "  " + "|" + "  ");
                }
                Console.WriteLine();
            }
            */

            //***********************************************************************************************************

            /* // doubler of numbers program
            double result = 0;
            Console.WriteLine("Welcome to the numbers doubler!");
            Console.WriteLine("\tNote:");
            Console.WriteLine("\t1) To exit, press anything neither nor numbers");
            Console.WriteLine("\t2) If you pressed anything neither nor numbers the program will stop and will show you the total doubled numbers");
            for (int i = 1; ; i++)
            {
                try
                {
                    switch (i)
                    {
                        case 1:
                            Console.Write("Enter {0}st number: ", i);
                            break;
                        case 2:
                            Console.Write("Enter {0}nd number: ", i);
                            break;
                        case 3:
                            Console.Write("Enter {0}rd number: ", i);
                            break;
                        default:
                            Console.Write("Enter {0}th number: ", i);
                            break;
                    }
                    double num = double.Parse(Console.ReadLine());
                    result += num;
                }
                catch (FormatException)
                {
                    Console.WriteLine("The sum of the numbers is: " + result);
                    break;
                }
            }
            */

            //***********************************************************************************************************

            /* // matrices operations calculator
            Console.WriteLine("Welcome to the matrices operations calculator");
            Console.WriteLine("_____________________________________________");

            double[,] matrix1 = new double[0, 0], matrix2 = new double[0, 0], result = new double[0, 0];
            int operation = 0, attempts = 0;
            do
            {
                Console.WriteLine("\nChoose an operation:");
                Console.WriteLine("\t1. Addition");
                Console.WriteLine("\t2. Subtraction");
                Console.WriteLine("\t3. Multiplication");
                Console.WriteLine("\t4. Transpose");
                Console.WriteLine("\t5. Determinant");
                Console.WriteLine("\t6. Exit");
                do
                {
                    while (true)
                    {
                        try
                        {
                            attempts++;
                            if (attempts > 1)
                            {
                                Console.WriteLine("Invalid Input!");
                            }
                            Console.WriteLine("Enter your choice (1 - 6): ");
                            Console.Write("\tOperation: ");
                            operation = int.Parse(Console.ReadLine());
                            break;
                        }
                        catch (FormatException)
                        {
                        }
                    }
                } while (operation < 1 || operation > 6);

                if (operation == 1)
                {
                    matricesAddition();
                    attempts = 0;
                }
                else if (operation == 2)
                {
                    matricesSubtraction();
                    attempts = 0;
                }
                else if (operation == 3)
                {
                    matricesMultiplication();
                    attempts = 0;
                }
                else if (operation == 4)
                {
                    matricesTranspose();
                    attempts = 0;
                }
                //else if (operation == 5)
                //{
                //    matricesDeterminant();
                //    attempts = 0;
                //}
                //else if (operation == 6)
                //{
                //    break;
                //}
            
            } while (operation != 6);
            Console.WriteLine("Good Bye!");
            */

            //***********************************************************************************************************

            /* // First name trimmer
            Console.Write("Enter your full name here: \n\t>>> ");
            string fullName = Console.ReadLine(), firstName;
            char[] x = fullName.ToCharArray();
            int counter = 0;
            foreach (char c in x)
            {
                if (c == ' ')
                {
                    break;
                }
                counter += 1;
            }
            if (counter < fullName.Length)
            {
                firstName = fullName.Substring(0, counter);
            }
            else
            {
                firstName = fullName;
            }
            Console.WriteLine("Your first name is: " + firstName + " Right?");
            */

            //***********************************************************************************************************

            /*Console.WriteLine("***Fizz Buzz Game***");
            int[] numbers = new int[75];
            int num;
            

            for (int i = 0; i < numbers.Length; i++)
            {
                num = numbers[i] = i;
                if (num % 15 == 0)
                {
                    Console.WriteLine($"\t{num} Fizz Buzz!");
                }
                else if (num % 3 == 0)
                {
                    Console.WriteLine($"\t{num} Fizz!");
                }
                else if (num % 5 == 0)
                {
                    Console.WriteLine($"\t{num} Buzz!");
                }
                else
                {
                    Console.WriteLine(num);
                }
            }*/

            //***********************************************************************************************************



            //***********************************************************************************************************



            //***********************************************************************************************************



            //***********************************************************************************************************



            //***********************************************************************************************************


            Console.ReadKey();
        }
        static void matricesAddition()
        {
            int rows = 0, columns = 0;
            while (true)
            {
                try
                {
                    Console.WriteLine("\nChoose the size of the resultant matrix:");
                    Console.Write("\tEnter number of rows: ");
                    rows = int.Parse(Console.ReadLine());
                    Console.Write("\tEnter number of columns: ");
                    columns = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Input!");
                }
                finally
                {
                    Console.WriteLine("\t\t______________________");
                }
            }
            double[,] matrix1 = new double[rows, columns];
            double[,] matrix2 = new double[rows, columns];
            double[,] result = new double[rows, columns];

            Console.WriteLine("Matrix 1 elements:");
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row1 + 1, col1 + 1);
                    matrix1[row1, col1] = double.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix 2 elements:");
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row1 + 1, col1 + 1);
                    matrix2[row1, col1] = double.Parse(Console.ReadLine());
                }
            }
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    result[row1, col1] = matrix1[row1, col1] + matrix2[row1, col1];
                }
            }
            Console.WriteLine("\nThe result of addition:");
            for(int row1 = 0;row1 < result.GetLength(0); row1++)
            {
                for(int col1 = 0;col1 < result.GetLength(1); col1++)
                {
                    Console.Write(result[row1, col1] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void matricesSubtraction()
        {
            int rows = 0, columns = 0;
            while (true)
            {
                try
                {
                    Console.WriteLine("\nChoose the size of the resultant matrix:");
                    Console.Write("\tEnter number of rows: ");
                    rows = int.Parse(Console.ReadLine());
                    Console.Write("\tEnter number of columns: ");
                    columns = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Input!");
                }
                finally
                {
                    Console.WriteLine("\t\t______________________");
                }
            }
            double[,] matrix1 = new double[rows, columns];
            double[,] matrix2 = new double[rows, columns];
            double[,] result = new double[rows, columns];

            Console.WriteLine("Matrix 1 elements:");
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row1 + 1, col1 + 1);
                    matrix1[row1, col1] = double.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix 2 elements:");
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row1 + 1, col1 + 1);
                    matrix2[row1, col1] = double.Parse(Console.ReadLine());
                }
            }
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    result[row1, col1] = matrix1[row1, col1] - matrix2[row1, col1];
                }
            }
            Console.WriteLine("\nThe result of subtraction:");
            for (int row1 = 0; row1 < result.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < result.GetLength(1); col1++)
                {
                    Console.Write(result[row1, col1] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void matricesMultiplication()
        {
            int rows1 = 0, columns1 = 0, rows2 = 0, columns2 = 0;
            // Receiving first matrix from user
            while (true)
            {
                try
                {
                    Console.WriteLine("\nChoose the size of first matrix:");
                    Console.Write("\tEnter number of rows: ");
                    rows1 = int.Parse(Console.ReadLine());
                    Console.Write("\tEnter number of columns: ");
                    columns1 = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Input!");
                }
                finally
                {
                    Console.WriteLine("\t\t______________________");
                }
            }
            // Receiving second matrix from user
            while (true)
            {
                try
                {
                    Console.WriteLine("Choose the size of second matrix:");
                    Console.Write("\tEnter number of rows: ");
                    rows2 = int.Parse(Console.ReadLine());
                    Console.Write("\tEnter number of columns: ");
                    columns2 = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Input!");
                }
                finally
                {
                    Console.WriteLine("\t\t______________________");
                }
            }
            if(columns1 != rows2)
            {
                Console.WriteLine("The multiplication is not possible!");
                return;
            }
            // Declaring Matrices
            double[,] matrix1 = new double[rows1, columns1];
            double[,] matrix2 = new double[rows2, columns2];
            double[,] result = new double[rows1, columns2];
            // Matrix 1 elements assigning
            Console.WriteLine("Matrix 1 elements:");
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row1 + 1, col1 + 1);
                    matrix1[row1, col1] = double.Parse(Console.ReadLine());
                }
            }
            // Matrix 2 elements assigning
            Console.WriteLine("Matrix 2 elements:");
            for (int row2 = 0; row2 < matrix2.GetLength(0); row2++)
            {
                for (int col2 = 0; col2 < matrix2.GetLength(1); col2++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row2 + 1, col2 + 1);
                    matrix2[row2, col2] = double.Parse(Console.ReadLine());
                }
            }
            // Multiplication Operation {Matrix 1 * Matrix 2}
            for (int row1 = 0; row1 < matrix1.GetLength(0); row1++)
            {
                for (int col2 = 0; col2 < matrix2.GetLength(1); col2++)
                {
                    for (int col1 = 0; col1 < matrix1.GetLength(1); col1++)
                    {
                        result[row1, col2] += matrix1[row1, col1] * matrix2[col1, col2];
                    }
                }
            }
            // Printing Result
            Console.WriteLine("\nThe result of multiplication:");
            for (int row1 = 0; row1 < result.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < result.GetLength(1); col1++)
                {
                    Console.Write(result[row1, col1] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void matricesTranspose()
        {
            int rows = 0, columns = 0;
            while (true)
            {
                try
                {
                    Console.WriteLine("\nChoose the size of the resultant matrix:");
                    Console.Write("\tEnter number of rows: ");
                    rows = int.Parse(Console.ReadLine());
                    Console.Write("\tEnter number of columns: ");
                    columns = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Input!");
                }
                finally
                {
                    Console.WriteLine("\t\t______________________");
                }
            }
            double[,] matrix = new double[rows, columns];
            double[,] result = new double[columns, rows];

            Console.WriteLine("Matrix elements:");
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    Console.Write("\tElement[{0},{1}]: ", row + 1, col + 1);
                    matrix[row, col] = double.Parse(Console.ReadLine());
                }
            }
            for (int row = 0; row < result.GetLength(0); row++)
            {
                for (int col = 0; col < result.GetLength(1); col++)
                {
                    result[row, col] = matrix[col, row];
                }
            }
            Console.WriteLine("\nThe transpose matrix:");
            for (int row1 = 0; row1 < result.GetLength(0); row1++)
            {
                for (int col1 = 0; col1 < result.GetLength(1); col1++)
                {
                    Console.Write(result[row1, col1] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void appendIn(int[] array, int value)
        {
            int[] temp = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                temp[i] = array[i];
            }
            array = new int[temp.Length + 1];
            for (int i = 0; i < array.Length; i++)
            {
                if (i < array.Length - 1)
                {
                    array[i] = temp[i];
                }
                else
                {
                    array[i] = 6;
                }
            }
        }

    }
}
