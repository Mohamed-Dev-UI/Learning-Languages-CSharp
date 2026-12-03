// Ignore Spelling: Mage mana Crit OOP

using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace LearningOOP
{
    /* // First simple class learning app
    internal class Program
    {
        static void Main()
        {
            
            Messages.Hi();
            Messages.Waiting();
            Messages.Bye();
            

        }
    }
    */

    //**************************************************************************************

    /* // Objects
    internal class Program
    {
        static void Main()
        {
            Human human1 = new Human();
            human1.Eat();
            human1.Sleep();
        }
        
    }
    internal class Human
    {
        public string name = "Null";
        public int age;

        public void Eat()
        {
            Console.WriteLine($"{name} is eating.");
        }
        public void Sleep()
        {
            Console.WriteLine($"{name} is sleeping.");
        }
    }
    */

    //**************************************************************************************

    /* // Constructor (Ex. no.1)
    internal class Program
    {
        static void Main()
        {
            Human human1 = new Human();
            human1.Eat();
            human1.Sleep();
        }
    }

    class Human
    {
        public string name;
        public int age;

        public Human(string name = "Error 404 name not found!", int age = 0)
        {
            this.name = name;
            this.age = age;
        }

        public void Eat()
        {
            Console.WriteLine($"{name} is eating.");
        }
        public void Sleep()
        {
            Console.WriteLine($"{name} is sleeping.");
        }
    } 
    */

    //**************************************************************************************

    /* // Constructor (Ex. no.2)
    internal class Program
    {
        static void Main(string[] args)
        {
            Cars car1 = new Cars("Ferrari", "M-42", "Red", 1995);
            car1.Make();
            car1.Model();
            car1.Color();
            car1.Year();

        }
    }
    class Cars
    {
        public string make, model, color;
        public int year;

        public Cars(string make, string model, string color, int year)
        {
            this.make = make;
            this.model = model;
            this.color = color;
            this.year = year;
        }
        public void Make()
        {
            Console.WriteLine($"This car is made in {make}");
        }
        public void Model()
        {
            Console.WriteLine($"The car model is: {model}");
        }
        public void Color()
        {
            Console.WriteLine($"The color of the car is: {color}");
        }
        public void Year()
        {
            Console.WriteLine($"The car is made in year: {year}");
        }
    }
    */

    //**************************************************************************************

    /* // Static Modifier
    internal class Program
    {
        static void Main(string[] args)
        {
            Race car1 = new Race("Ferrari", "M-40", "Marco", 1);
            Race car2 = new Race("Ford", "L-40", "Marco", 2);

            Race.StartRace();
            Race.EndRace();
        }
    }
    class Race
    {
        public string made, model, driver;
        public int rank;
        public static int numberOfCars;

        public Race(string made, string model, string driver, int rank)
        {
            this.made = made;
            this.model = model;
            this.driver = driver;
            this.rank = rank;
            numberOfCars++;
        }
        public static void StartRace()
        {
            Console.WriteLine("Start the race!");
            Console.WriteLine($"The number of cars: {numberOfCars}");
        }
        public static void EndRace()
        {
            Console.WriteLine("The race has ended!");
        }
    }
    */

    //**************************************************************************************

    /* // Some advanced ways
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new();
            int x = random.Next(4, 8);
            Console.WriteLine(x);
            Vehicles v = new (false, "Working");
            Console.WriteLine(v.state);
            Console.WriteLine(v.isVehicle);
        }
    }
    class Vehicles (bool isVehicle, string state)
    {
        public bool isVehicle = isVehicle;
        public string state = state;
    }
    */

    //**************************************************************************************

    /* // List of objects
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle[] car = new Vehicle[3];
            car[0] = new("Mustang");
            Console.WriteLine(car[0]);
        }
    }
    class Vehicle (string model)
    {
        public string model = model;

        public override string ToString()
        {
            return $"Model: {model}";
        }
    }
    */

    //**************************************************************************************

    /* // Overriding a variable in parent classes
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new();
            Console.WriteLine(car.name);
        }
    }
    class Vehicle
    {
        public string name = "Vehicle", color;

        public void CallName()
        {
            Console.WriteLine($"This is a {name}");
        }
    }
    class Car : Vehicle
    {
        public new string name = "Car";
    }
    class Bicycle : Vehicle
    {
        public new string name = "Bicycle";
    }
    class Boat : Vehicle
    {
        public new string name = "Boat";
    }
    */

    //**************************************************************************************

    /* // Just silly thing:)
    internal class Program
    {
        static void Main(string[] args)
        {
            Lion lion = new();
            lion.Chasing();
            Console.WriteLine("After looking for the food!");
            Sleep(1);
            Console.WriteLine("The lion is near to his food!");
            Sleep(1);
            Console.WriteLine("Oh No! the prey is running away!!");
            Sleep(3);
            Console.WriteLine("After a big run between the lion and the prey, the lion finally...");
            Sleep(2);
            lion.Eating();
        }
        static void Sleep(int seconds)
        {
            Thread.Sleep(seconds * 1000);
        }
    }
    interface IPrey
    {
        void Escaping();
    }
    interface IPredator
    {
        void Chasing();
        void Eating();
    }
    class Rabbit : IPrey
    {
        public void Escaping()
        {
            Console.WriteLine("The rabbit runs away!");
        }
    }
    class Lion : IPredator
    {
        public void Chasing()
        {
            Console.WriteLine("The lion searches for the food!");
        }
        public void Eating()
        {
            Console.WriteLine("The lion is eating the food!");
        }
    }
    */

    //**************************************************************************************

    //class Program
    //{
    //    static void Main(string[] args)
    //    {

    //    }
    //}
    //interface IRewardsRarity
    //{
    //    void Common();
    //    void Uncommon();
    //    void SuperCommon();
    //    void Rare();
    //    void SuperRare();
    //    void Epic();
    //    void SuperEpic();
    //    void Mythic();
    //    void SuperMythic();
    //    void Legendary();
    //    void SuperLegendary();
    //    void Underrated();
    //}
    //interface IRewardsMaterial
    //{
    //    void Leathers();
    //    void Wood();
    //    void Copper();
    //    void Aluminum();
    //    void Iron();
    //    void Diamond();
    //    void Mithril();
    //    void Emerald();
    //}

    //class GetReward
    //{
    //    public static string Rarity()
    //    {
    //        double percent = GetRandom();
    //        double common   = 15.54887956;
    //        double uncommon = common + 7.45158797;
    //        double rare     = uncommon + 4.15484848;
    //        double superRare = rare + 14.15484848


    //        if (percent <= common)
    //        {
    //            return "Common";
    //        }
    //        else if (percent <= uncommon)
    //        {
    //            return "uncommon";
    //        }
    //        else if (percent <= rare)
    //        {
    //            return "rare";
    //        }
    //    }
    //    static double GetRandom()
    //    {
    //        Random random = new();
    //        return random.Next(0, 101) + random.NextDouble() + random.NextDouble();
    //    }
    //}

    //**************************************************************************************

    /* // Polymorphism
    class Program
    {
        static void Main(string[] args)
        {
            Grandparents grandparents = new();
            Parents parents = new();
            Sons sons = new();

            Family[] family = {grandparents, parents, sons};

            foreach (Family person in family)
            {
                person.SayName();
            }
        }
    }
    class Family
    {
        public virtual void SayName()
        {
            Console.WriteLine($"The family name is: Salem");
        } 
    }
    class Grandparents : Family
    {
        public override void SayName()
        {
            Console.WriteLine($"The grandfather name is: Salem");
            Console.WriteLine($"The grandmother name is: Karima");
        }
    }
    class Parents : Family
    {
        public override void SayName()
        {
            Console.WriteLine($"The father name is: Karim");
            Console.WriteLine($"The mother name is: Noor");
        }
    }
    class Sons : Family
    {
        public override void SayName()
        {
            Console.WriteLine($"The son name is: Khalid");
            Console.WriteLine($"The daughter name is: Lila");
        }
    }
    */

    //**************************************************************************************

    /* // Interface
    class Program
    {
        static void Main(string[] args)
        {
            Rabbit rabbit = new();
            Lion lion = new();
            Fish fish = new();
            rabbit.Flee();
            lion.Hunt();
            fish.Flee();
            fish.Hunt();

        }
    }
    interface IPrey
    {
        void Flee();
    }
    interface IPredator
    {
        void Hunt();
    }
    class Rabbit : IPrey
    {
        public void Flee()
        {
            Console.WriteLine("The rabbit runs away!");
        }
    }
    class Lion : IPredator
    {
        public void Hunt()
        {
            Console.WriteLine("The lion searches for food!");
        }
    }
    class Fish : IPrey, IPredator
    {
        public void Flee()
        {
            Console.WriteLine("The fish swims away!");
        }
        public void Hunt()
        {
            Console.WriteLine("The fish searches for food!");
        }
    }
    */

    //**************************************************************************************

    /* // Exercise no.1 (To-DO List app)
    class Program
    {
        static void Main(string[] args)
        {
            int choice;
            string quit = "N";
            List<string> tasks = new(), deskription = new();

            Console.WriteLine("\t\t\t***To-Do List app***");
            Console.WriteLine("Starting app...");
            Thread.Sleep(2000);
            do
            {
                choice = Questions.Operation();
                switch (choice)
                {
                    case 1:
                        Operations.AddTask(ref tasks, ref deskription);
                        Sleep(0.5);
                        break;
                    case 2:
                        Operations.ViewTasks(tasks, deskription);
                        Sleep(3);
                        break;
                    case 3:
                        Operations.EditTask(ref tasks, ref deskription);
                        Sleep(0.5);
                        break;
                    case 4:
                        Operations.MoveTask(ref tasks, ref deskription);
                        Sleep(0.5);
                        break;
                    case 5:
                        Operations.DuplicateTask(ref tasks, ref deskription);
                        Sleep(0.5);
                        break;
                    case 6:
                        Operations.RemoveTask(ref tasks, ref deskription);
                        Sleep(0.5);
                        break;
                    case 7:
                        Operations.ClearTasks(ref tasks, ref deskription);
                        Sleep(0.5);
                        break;
                    default:
                        quit = Questions.Quit();
                        if (quit == "N") Sleep(0.5);
                        break;
                }
            } while (quit == "N");
            Console.WriteLine("Exiting app.");
            Thread.Sleep(1000);
            Console.WriteLine("Exiting app..");
            Thread.Sleep(1000);
            Console.WriteLine("Exiting app...");
            Console.WriteLine("Thanks for using the app!");
        }
        static void Sleep(double seconds)
        {
            Console.WriteLine("Wait a second...");
            Thread.Sleep(Convert.ToInt32(seconds * 1000));
        }
    }
    class Questions
    {
        public static int Operation()
        {
            int attempts = 0, choice = 0;
            do
            {
                Console.WriteLine(attempts++ == 0 ? "\nChoose one of the following operations:" : "\nPress {1-6} only, please.");
                Console.WriteLine("\t1. Add task.");
                Console.WriteLine("\t2. View tasks.");
                Console.WriteLine("\t3. Edit task.");
                Console.WriteLine("\t4. Move task.");
                Console.WriteLine("\t5. Duplicate task.");
                Console.WriteLine("\t6. Remove task.");
                Console.WriteLine("\t7. Clear all tasks.");
                Console.WriteLine("\t8. Quit.");
                while (true)
                {
                    try
                    {
                        Console.Write("Press the number of the operation, please.\n\t>>> ");
                        choice = int.Parse(Console.ReadLine());
                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid Input!");
                    }
                }
            } while (choice >= 9 || choice <= 0);
            return choice;
        }
        public static string Quit()
        {
            int attempts = 0;
            string question = "N";
            do
            {
                Console.Write(attempts++ == 0? "Confirm exiting the app? {\"Y\" for yes, \"N\" for no}\n\t>>> " : "Press \"Y\" or \"N\" only, please.\n\t>>> ");
                question = Console.ReadLine().ToUpper();
            }while (question != "N" && question != "Y");
            return question;
        }
    }
    class Operations
    {
        public static void AddTask(ref List<string> tasks, ref List<string> description)
        {
            int attempts = 0;
            string task;
            bool check;
            do
            {
                Console.Write(attempts++ == 0 ? "Enter the task name: \n\t>>> " : "The name can't be empty.\n\t>>> ");
                task = Console.ReadLine();
                check = Check.IsSpaces(task);
            } while (check);
            tasks.Add(task);
            Console.Write("Enter the description of the task\n\t>>> ");
            description.Add(Console.ReadLine());
        }
        public static void ViewTasks(List<string> tasks, List<string> description)
        {
            if (tasks.Count == 0) Console.WriteLine("The list is empty:(");
            else
            {
                Console.WriteLine("\t\t\t***Tasks***");
                for (int i = 1; i <= tasks.Count; i++)
                {
                    Console.WriteLine(description[i - 1] != ""? "Task no." + i + ":\n\tname: " + tasks[i - 1] + " | Description: " + description[i - 1] : "Task no." + i + ":\n\tname: " + tasks[i - 1] + " | There is no description");
                }
            }
        }
        public static void EditTask(ref List<string> tasks, ref List<string> description)
        {
            ViewTasks(tasks, description);
            if (tasks.Count != 0)
            {
                int attempts = 0, choice = 0;
                bool check;
                string temp;
                do
                {
                    while (true)
                    {
                        try
                        {
                            if (tasks.Count > 1)
                            {
                                Console.Write(attempts++ == 0 ? "\nPress the task number {1-" + tasks.Count + "} to edit\n\t>>> " : "\nPress {1-" + tasks.Count + "} only, please.\n\t>>> ");
                                choice = int.Parse(Console.ReadLine()) - 1;
                                break;
                            }
                            else if (tasks.Count == 1) 
                            {
                                choice = 0;
                                break;
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid Input!");
                        }
                    }
                } while (choice >= tasks.Count || choice < 0);
                attempts = 0;
                do
                {
                    Console.Write(attempts++ == 0 ? "Enter a new name: (Press {-1} to go back to the menu, {-2} to leave the name without editing)\n\t>>> " : "The name can't be empty.\n\t>>> ");
                    temp = Console.ReadLine();
                    check = Check.IsSpaces(temp);
                } while (check);
                switch (temp)
                {
                    case "-1":
                        Console.WriteLine("Going back to the home page...");
                        return;
                    case "-2":
                        break;
                    default:
                        tasks[choice] = temp;
                        break;
                }

                Console.Write("Enter a new description: (Press {-1} to go back to the menu)\n\t>>> ");
                temp = Console.ReadLine();
                switch (temp)
                {
                    case "-1":
                        Console.WriteLine("Going back to the home page...");
                        return;
                    default:
                        description[choice] = temp;
                        break;
                }
            }
        }
        public static void MoveTask(ref List<string> tasks, ref List<string> description)
        {
            if (tasks.Count == 0)
            {
                ViewTasks(tasks, description);
            }
            else if (tasks.Count == 1)
            {
                Console.WriteLine("We can't do this operation currently, as there is only one task:(");
            }
            else
            {
                int attempts = 0, from, to;
                string temp;
                do
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write(attempts++ == 0 ? $"Press the task number to move{"{1-" + tasks.Count + "}"}:\n\t>>> " : $"Press {"{1-" + tasks.Count + "}"} only, please.\n\t>>> ");
                            from = int.Parse(Console.ReadLine()) - 1;
                            break;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid Input!");
                        }
                    }
                } while (from >= tasks.Count || from < 0);
                attempts = 0;
                do
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write(attempts++ == 0 ? $"Press the desired location number {"{1-" + tasks.Count + "}"}:\n\t>>> " : $"Press {"{1-" + tasks.Count + "}"} only, please.\n\t>>> ");
                            to = int.Parse(Console.ReadLine()) - 1;
                            break;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid Input!");
                        }
                    }
                } while (to >= tasks.Count || to < 0);
                temp = tasks[from];
                tasks.RemoveAt(from);
                tasks.Insert(to, temp);
                temp = description[from];
                description.RemoveAt(from);
                description.Insert(to, temp);
            }
        }
        public static void DuplicateTask(ref List<string> tasks, ref List<string> description)
        {
            ViewTasks(tasks, description);
            if (tasks.Count != 0)
            {
                int attempts = 0, index;
                do
                {
                    while (true)
                    {
                        try
                        {
                            if (tasks.Count > 1)
                            {
                                Console.Write(attempts++ == 0 ? "\nPress the task number {1-" + tasks.Count + "} to duplicate\n\t>>> " : "\nPress {1-" + tasks.Count + "} only, please.\n\t>>> ");
                                index = int.Parse(Console.ReadLine()) - 1;
                                break;
                            }
                            else if (tasks.Count == 1)
                            {
                                index = 0;
                                break;
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid Input!");
                        }
                    }
                } while (index >= tasks.Count || index < 0);
                tasks.Add(tasks[index]);
                description.Add(description[index]);
            }
        }
        public static void RemoveTask(ref List<string> tasks, ref List<string> description)
        {
            ViewTasks(tasks, description);
            if (tasks.Count != 0)
            {
                int attempts = 0, index = 0;
                string choice;
                do
                {
                    if (tasks.Count > 1)
                    {
                        do
                        {
                            Console.Write(attempts++ == 0 ? $"\nPress the task number to remove {"{1-" + tasks.Count + "}"}:\n\t>>> " : $"Press {"{1-" + tasks.Count + "}"} only, please.\n\t>>> ");
                            while (true)
                            {
                                try
                                {
                                    index = int.Parse(Console.ReadLine()) - 1;
                                    break;
                                }
                                catch (FormatException)
                                {
                                    Console.WriteLine("Invalid Input!");
                                }
                            }
                        } while (index >= tasks.Count || index < 0);
                    } else { index = 0; }
                    attempts = 0;
                    do
                    {
                        Console.Write(attempts++ == 0 ? "Confirm removing the task? {\"Y\" for yes, \"N\" for no}\n\t>>> " : "Press \"Y\" or \"N\" only, please.\n\t>>> ");
                        choice = Console.ReadLine().ToUpper();
                    } while (choice != "N" && choice != "Y");
                } while (index >= tasks.Count || index < 0);
                if (choice == "Y")
                {
                    tasks.RemoveAt(index);
                    description.RemoveAt(index);
                }
                else
                {
                    Console.WriteLine("Returning to the home page...");
                    Thread.Sleep(1000);
                }
            }
        }
        public static void ClearTasks(ref List<string> tasks, ref List<string> description)
        {
            if (tasks.Count != 0)
            {
                int attempts = 0;
                string question = "N";
                do
                {
                    Console.Write(attempts++ == 0 ? "Confirm Clearing the tasks? {\"Y\" for yes, \"N\" for no}\n\t>>> " : "Press \"Y\" or \"N\" only, please.\n\t>>> ");
                    question = Console.ReadLine().ToUpper();
                } while (question != "N" && question != "Y");
                if (question == "Y")
                {
                    tasks.Clear();
                    Console.WriteLine("Clearing Tasks...");
                    Thread.Sleep(1000);
                }
            }
            else Console.WriteLine("The list is empty:(");
        }
    }
    class Check
    {
        public static bool IsSpaces(string sentence)
        {
            char[] array = sentence.ToCharArray();
            int counter = 0;
            foreach (char character in array)
            {
                if (character == ' ')
                {
                    counter++;
                }
            }
            if (counter == array.Length || sentence == "")
            {
                return true;
            }
            return false;
        }
    }
    

    //**************************************************************************************

    /* // List of objects
    class Program
    {
        static void Main(string[] args)
        {
            List<Family> family = new();
            family.Add(new());
            family[0].name = "Khalid";
            Console.WriteLine(family[0].name);
        }
    }
    class Family
    {
        public string name;
    }
    */

    //**************************************************************************************

    /* // Properties (Get & Set)
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new();
            Console.Write("Enter the speed you have:\n\t>>> ");
            car.Speed = int.Parse(Console.ReadLine());
        }
    }
    class Car
    {
        private double speed;
        private bool exceedLimit;

        public double Speed
        {
            get { return speed; } // If the user didn't ask to rewrite the variable value, then (get) works
            set // If the user asked to rewrite the variable value, then (set) works
            {
                exceedLimit = value > 500;
                if (exceedLimit)
                {
                    Console.WriteLine("Your speed: " + value);
                    Console.WriteLine("The speed exceeds the limit!");
                }
                else
                {
                    Console.WriteLine("Your speed: " + value);
                    Console.WriteLine("Go ahead, bro!");
                }
            }
        }
    }
    */

    //**************************************************************************************

    /* Functions solver
    class Program
    {
        static void Main(string[] args)
        {
            double changeRate = 0.25, start = -3, end = 1;

            for (double x = start; x < end; x += changeRate)
            {
                //if (x >= -2 && x < -3 / 2)
                //{
                //    continue;
                //}
                Console.WriteLine("When x = {0}", x);
                Console.WriteLine(Equation(x) ? "The number is valid!" : "The number is not valid!");
            }
        }
        static bool Equation(double x)
        {
            // bool equation = (1 / Math.Abs(x + 1)) <= (1 / Math.Abs(x + 2));
            bool equation = Math.Abs(x) + Math.Abs(x + 1) <= 3;
            return equation;
        }
    }
    */

    //**************************************************************************************
    /*
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\tWelcome to the dice enemies game!");
            Player player = new(10, 100, 50, 1);
            
        }
        static int RollDice()
        {
            Random random = new();
            int dice = random.Next(1, 7);
            return dice;
        }
        static char GetChoice()
        {
            char choice;
            SByte attempts = 0;
            do
            {
                Console.WriteLine(attempts++ == 0 ? "Press \"Y\" for yes, \"N\" for no:\n\t>>> " : "Press \"Y\" or \"N\" only, please:\n\t>>> ");
                choice = Convert.ToChar(Console.ReadLine().ToUpper());
            } while (choice != 'Y' && choice != 'N');
            
            

        }
    }
    class Attributes(double attackPoints, double health, double defense, int level)
    {
        public double attackPoints = attackPoints, health = health, defense = defense;
        public int level = level;
        public void Attack()
        {
            
        }
    }
    class Player(double attackPoints, double health, double defense, int level) : Attributes(0, 0, 0, 0)
    {

    }
    internal class Enemy(double attackPoints, double health, double defense, int level) : Attributes(0,0,0,0)
    {
        
    }
    */

    //**************************************************************************************

    /* Silly thing with dices
    class Program
    {
        public static string inputSuffix = "\n\t>>> "; 
        static void Main(string[] args)
        {
            
            int dice, computerDice;
            UserInputs dice1 = new();
            Console.Write("Enter your dice number:" + inputSuffix);
            dice1.Dice = int.Parse(Console.ReadLine());
            computerDice = RollDice();
        }
        static int RollDice()
        {
            Random random = new();
            return random.Next(1, 7);
        }
    }
    class UserInputs
    {
        int dice;
        char yOrN;
        
        public int Dice
        {
            get { return dice; }
            set
            {
                bool diceOutOfRange = value > 6 || value < 1;
                int attempts = 1;
                if (diceOutOfRange)
                {
                    while (true)
                    {
                        Console.WriteLine(attempts++ % 2 != 0 ? "The dice numbers are (1-6), idiot!" : "Somehow I prevent myself from fucking you right now!!!!!\nEnter a damn right number!!");
                        Console.Write("Enter it again:" + Program.inputSuffix);
                        value = int.Parse(Console.ReadLine());
                        diceOutOfRange = value > 6 || value < 1;
                        if (!diceOutOfRange)
                        {
                            dice = value;
                            break;
                        }
                    }
                }
                else
                {
                    dice = value;
                }
            }
        }
    }
    */

    //**************************************************************************************

    /* // Auto-Implemented Properties
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new("Porsche");
            Console.WriteLine(car.Model);
        }
    }
    class Car
    {
        public string Model { get; set; }
        public Car(string Model)
        {
            this.Model = Model;
        }
        
    }
    class Bicycle
    {
        public string Model { get; }
        public Bicycle(string Model)
        {
            this.Model = Model;
        }

    }
    */

    //**************************************************************************************

    /* // Rarity Rewards (For Games)
    class Program
    {
        static void Main(string[] args)
        {
            string reward;
            double common = 0, superCommon = 0, unCommon = 0, rare = 0, superRare = 0, betaRare = 0, epic = 0, mythic = 0, legendary = 0, x = 100;
            for (int i = 0; i < x; i++)
            {
                reward = Rewards.Chest();
                switch (reward)
                {
                    case "Common":
                        common++;
                        break;
                    case "Super Common":
                        superCommon++;
                        break;
                    case "Uncommon":
                        unCommon++;
                        break;
                    case "Rare":
                        rare++;
                        break;
                    case "Super Rare":
                        superRare++;
                        break;
                    case "Beta Rare":
                        betaRare++;
                        break;
                    case "Legendary":
                        legendary++;
                        break;
                    case "Epic":
                        epic++;
                        break;
                    case "Mythic":
                        mythic++;
                        break;
                }
            }
            Console.WriteLine("Common: " + (common/x)*100);
            Console.WriteLine("Super Common: " + (superCommon/x)*100);
            Console.WriteLine("Uncommon: " + (unCommon/x)*100);
            Console.WriteLine("Rare: " + (rare/x)*100);
            Console.WriteLine("Super Rare: " + (superRare/x)*100);
            Console.WriteLine("Beta Rare: " + (betaRare/x)*100);
            Console.WriteLine("Epic: " + (epic / x) * 100);
            Console.WriteLine("Mythic: " + (mythic/x)*100);
            Console.WriteLine("Legendary: " + (legendary/x)*100);
            
        }
    }
    class RarityType
    {
        public static double Common { get { return 42.88874508; } }
        public static double Rare { get { return Common + 33.85953559; } }
        public static double Epic { get { return Rare + 20.31572136; } }
        public static double Mythic { get { return Epic + 2.934493085; } }
        public static double Legendary { get { return Mythic + 0.001504883; } }
    }
    class RarityLevel
    {
        // Common Type
        public static double Common { get { return 100; } }
        public static double SuperCommon { get { return Common + 60; } }
        public static double UnCommon { get{ return SuperCommon + 10; } }
        // Rare Type
        public static double Rare { get { return 100; } }
        public static double SuperRare { get { return Rare + 55; } }
        public static double BetaRare { get { return SuperRare + 9; } }
        // Epic Type
        public static double Epic { get { return 100; } }
        public static double SuperEpic { get { return Epic + 50; } }
        public static double MegaEpic { get { return SuperEpic + 8; } }
        // Mythic Type
        public static double Mythic { get { return 100; } }
        public static double SuperMythic { get { return Mythic + 45; } }
        public static double UltraMythic { get { return SuperMythic + 7; } }
        // Legendary Type
        public static double Legendary { get { return 100; } }
        public static double SuperLegendary { get { return Legendary + 20; } }
        public static double Underrated { get { return SuperLegendary + 0.01; } }
    }
    
    class Rewards
    {
        static public string Chest()
        {
            double reward = RandomType();
            if (reward <= RarityType.Common)
            {
                reward = RandomLevel(RarityLevel.UnCommon);
                if (reward <= RarityLevel.Common)
                {
                    return "Common";
                }
                else if (reward <= RarityLevel.SuperCommon)
                {
                    return "Super Common";
                }
                else
                {
                    return "Uncommon";
                }
            }
            else if (reward <= RarityType.Rare)
            {
                reward = RandomLevel(RarityLevel.BetaRare);
                if (reward <= RarityLevel.Rare)
                {
                    return "Rare";
                }
                else if (reward <= RarityLevel.SuperRare)
                {
                    return "Super Rare";
                }
                else
                {
                    return "Beta Rare";
                }
            }
            else if (reward <= RarityType.Epic)
            {
                reward = RandomLevel(RarityLevel.MegaEpic);
                if (reward <= RarityLevel.Epic)
                {
                    return "Epic";
                }
                else if (reward <= RarityLevel.SuperEpic)
                {
                    return "Super Epic";
                }
                else
                {
                    return "Mega Epic";
                }
            }
            else if (reward <= RarityType.Mythic)
            {
                reward = RandomLevel(RarityLevel.UltraMythic);
                if (reward <= RarityLevel.Mythic)
                {
                    return "Mythic";
                }
                else if (reward <= RarityLevel.SuperMythic)
                {
                    return "Super Mythic";
                }
                else
                {
                    return "Ultra Mythic";
                }
            }
            else // Legendary
            {
                reward = RandomLevel(RarityLevel.Underrated);
                if (reward <= RarityLevel.Legendary)
                {
                    return "Legendary";
                }
                else if (reward <= RarityLevel.SuperLegendary)
                {
                    return "Super Legendary";
                }
                else
                {
                    return "Underrated";
                }
            }
        }
        static double RandomType()
        {
            Random random = new();
            return random.Next(0, (int)RarityType.Legendary + 1) + random.NextDouble();
        }
        static double RandomLevel(double maxRarity)
        {
            Random random = new();
            return random.Next(0, (int)maxRarity + 1) + random.NextDouble();
        }
    }
    */

    //**************************************************************************************

    /*// Constructors_1
    class TestPerson
    {
        static void Main(string[] args)
        {
            Person person1 = new("Mahmoud", 40);
            Person person2 = new(person1);
            Console.WriteLine(person2.GetDetails());
        }
    }
    class Person
    {
        private string name;
        private int age;
        public Person(Person person)
        {
            name = person.name;
            age = person.age;
        }
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        public string GetDetails()
        {
            return name + " is " + age;
        }
    }*/

    //**************************************************************************************

    /*// ASCII Code Alphabetic Characters
    class Program
    {
        static void Main(string[] args)
        {
            for (char i = 'A'; i <= 'z'; i++)
            {
                if (i > 'Z' && i < 'a') continue;
                if (i == 'a') Console.WriteLine("------");
                Console.WriteLine(i + ": " + (int)i);
            }
        }
    }*/

    //**************************************************************************************

    /*// this Keyword
    class Vehicles
    {
        double speed;
        string model;
        public Vehicles(double speed, string model)
        {
            this.speed = speed;
            this.model = model;
            PrintSpeed(this); // Same as the next line
            PrintModel();
        }
        public Vehicles(string model, double speed)
        {
            this.model = model;
            this.speed = speed;
            PrintModel();
            PrintSpeed(this);
        }
        public void PrintSpeed(Vehicles vehicle)
        {
            Console.WriteLine(speed);
        }
        public void PrintModel()
        {
            Console.WriteLine(model);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Vehicles car = new(45, "Ferrari");
            Vehicles bicycle = new("Verna", 20);
        }
    }*/

    //**************************************************************************************

    /*// Private constructor & static class
    class Person
    {
        public string? Name { get; set; }
        public Person? p { get; set; } // Note that we can create an object type property (from other classes or itself).
        private Person()
        {
            
        }
        public Person(string name) // We can make an overloaded public constructor if we want to create objects although default constructor is private
        {
            Name = name;
        }
        public static void Print(string name)
        {
            //Console.WriteLine(Name); // Note that we can't use a property that isn't static in a static method and vice versa without adding the prefix.
            Person person = new(); // We can create objects in the same class, even if the method is static.
            person.Name = name;
            Console.WriteLine(person.Name);
            // Console.WriteLine(name); // We can simplify the previous 2 lines using this line.
        }
    }
    static class Car
    {
        // Note that any thing in the static class should be static too.
        public static string? Model { get; set; }

        //public Person(string name) // We can't create constructors in a static class!!
        //{
        //
        //}
        public static void Print(string model)
        {
            // Person person = new(); // We can't create objects in a static class.
            Model = model;
            Console.WriteLine(Model);
            // Console.WriteLine(model); // We can simplify previous 2 lines using this line 
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // Person p = new(); // Note that we can't create objects from a class that it's default constructor is private.
            Person p = new("Mohamed");
            Console.WriteLine(p.Name);
            Person.Print("Khalid");

            // Car car = new(); // Note that now we can't instantiate any object from a static class
            Car.Print("Ferrari");
        }
    }*/

    //**************************************************************************************

    /*// Extension Methods
    class Program
    {
        static void Main(string[] args)
        {
            int x = 14;
            Console.WriteLine(x.Max(8, 13, 15, 36, 54, 97));
            Console.WriteLine(x.Min(8, 13, 15, 36, 54, 97));
            Console.WriteLine(x.Average(6));
            string PhoneNumber = "01559400107";
            Console.WriteLine(PhoneNumber.IsDigit() ? "This is a number" : "This isn't a number");
            Console.WriteLine("ASCII Code {65} char is: " + 65.ToChar());
        }
    }
    static class ExtensionMethods
    {
        public static int Max(this int val, params int[] numbers)
        {
            Array.Sort(numbers);
            return val > numbers[^1] ? val : numbers[^1];
        }
        public static int Min(this int val, params int[] numbers)
        {
            Array.Sort(numbers);
            return val < numbers[0] ? val : numbers[0];
        }
        public static int Average(this int val, params int[] numbers)
        {
            val += numbers.Sum();
            return val / (numbers.Length + 1);
        }
        public static bool IsDigit(this string val)
        {
            return int.TryParse(val, out int result);
        }
        public static char ToChar(this int ASCII_Code)
        {
            return (char)ASCII_Code;
        }
    }*/

    //**************************************************************************************

    /*// Extension Method to provide the ability to convert string to bool (0, empty => false | else => true)
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Hi" +  " Hi".ToBool());
        }
    }
    static class Extension
    {
        public static bool ToBool(this string val)
        {
            return val[0] switch
            {
                '0' => false,
                ' ' => false,
                _ => true
            };
        }
    }*/

    //**************************************************************************************

    /*// Extension Method to Count Words in a string (returns -1 if string is Empty)
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello_Mohamed".CountWords());
            Console.WriteLine("Hello123".CountWords());
        }
    }
    static class Extension
    {
        public static int CountWords(this string val)
        {
            return string.IsNullOrEmpty(val) switch
            {
                true => -1,
                _ => val.Split(' ').Length > 1 ? val.Split(' ').Length : val.Split('_').Length
            };
        }
    }*/

    //**************************************************************************************

    /*// Recursion Methods
    class Program
    {
        static void Main(string[] args)
        {
            int x = 3, y = 100000;
            Console.WriteLine("Factorial of {0}: {1}", x, Factorial(x));
            Console.WriteLine($"{x}^{y} = {x.Pow(y)}");
        }
        static int Factorial(int val)
        {
            if (val == 0)
            {
                return 1;
            }
            return val * Factorial(val - 1);
        }
    }
    static class Extension
    {
        public static long Pow(this int b, int p)
        {
            if (p == 1)
                return b;
            return b * b.Pow(p - 1);
        }
    }*/

    //**************************************************************************************

    /*// Power of number
    class Program
    {
        static void Main(string[] args)
        {
            double x, y;

            Console.Write("Enter the base number:\n\t>>> ");
            x = double.Parse(Console.ReadLine());

            Console.Write("Enter the power number:\n\t>>> ");
            y = double.Parse(Console.ReadLine());

            Console.WriteLine($"{x} ^ {y} = {x.PowerOf(y)}");
        }
    }
    static class Extension
    {
        public static double PowerOf(this double b, double p)
        {
            if (p == 1)
                return b;
            return b * b.PowerOf(p - 1);
        }
    }*/

    //**************************************************************************************

    /*// Static Constructor
    // Static Constructors are used to perform an operation for (only one time) at the first call of a class 
    class Program
    {
        static void Main(string[] args)
        {
            Counters Instance1 = new();
            Counters Instance2 = new();
            Counters Instance3 = new();
            Console.WriteLine("Instance Constructor is called: " + Counters.InstanceCounter + " times.");
            Console.WriteLine("Static Constructor is called: " + Counters.StaticCounter + " times.");
        }
    }
    class Counters
    {
        public static int StaticCounter { get; set; } // Note that if this field is not static we can't use it in a static constructor
        public static int InstanceCounter { get; set; } // Note that even if this is static we could use it in a non static constructor with no problem

        // This is a static constructor
        static Counters() // We can't add access modifiers or parameters on static constructors
        {
            StaticCounter++;
        }
        // This is the primary (Instance) constructor (it still available even if you delete it)
        public Counters()
        {
            InstanceCounter++;
        }
    }*/

    //**************************************************************************************

    /*// Another example on recursion
    using System;

    class Program
    {
        static int Binomial(int m, int h)
        {
            if (h == 0 || h == m)
                return 1;
            return Binomial(m - 1, h - 1) + Binomial(m - 1, h);
        }

        static void Main()
        {
            int m = 5, h = 2;
            Console.WriteLine(Binomial(m, h));
        }
    }*/

    //**************************************************************************************

    /*// Boxing & Unboxing
    class Program
    {
        static void Main()
        {
            int i = -123;
            object o = i;
            // i = 12 + o // This code can't be done as objects type doesn't have mathematical operators
            // Console.WriteLine((ulong)(long)i); // It's not related but this(converting to unsigned integer) doesn't remove the negative sign :(
            try
            {
                double j = (double)(int)o; // To cast an object you must => (targeted data_type)(object current data_type)object_name
                //double j = (double)(uint)o; // Note that even if the used data_type is unsigned of the same data_type of the object but still gives error
                Console.WriteLine("Unboxing OK.");
                Console.WriteLine(j);
            }
            catch (InvalidCastException e)
            {
                Console.WriteLine("{0} Error: Incorrect unboxing.", e.Message);
            }
        }
    }*/

    //**************************************************************************************

    /*// Boxing & Unboxing *VS* Generics
    class Program
    {
        // ✅ Good: No boxing, type-safe
        static void PrintNumber<T>(T num) where T : struct // Constraint to value types
        {
            // Console.WriteLine(num); // No casting needed
            // Console.WriteLine((int)num); // Note that you can't convert generics data_type to any other data_type
            if (num is int value)
            {
                Console.WriteLine(value + 1);
            }
            else
            {

                Console.WriteLine("Not Possible");
            }
        }
        static void Main(string[] args)
        {
            int i = 123;
            PrintNum(i); // No boxing! (T = int)

            // Also works with other value types
            double d = 45.6;
            PrintNumber(d); // No boxing! (T = double)
        }
        static void PrintNum(object o)
        {
            //Console.WriteLine((double)(int)o); // Note that conversion is the only thing that objects has more than generics
                                                 // but it can cause errors if object data_type is not the same of the native data_type you convert object to first
            Console.WriteLine(o);
        }
    }*/

    //**************************************************************************************

    /* // Inheritance
    class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new();
            animal.FeedAnimal();

            Dog germanSherpard = new();
            germanSherpard.FeedAnimal();
            germanSherpard.WalkDog();

            Bird parrot = new();
            parrot.Fly();

            Whale blueWhale = new();
            blueWhale.SwimSpeed();
        }
    }
    class Animal
    {
        public string AnimalName;
        public DateOnly AnimalBirthDate;
        public void FeedAnimal()
        {

        }
    }
    class Dog : Animal
    {
        public string DogBread;
        public string DogIntelligence;
        public int EasyToTrainLevel;
        public void WalkDog()
        {

        }
        public void TrainDog()
        {

        }
    }
    class Bird : Animal
    {
        public string BirdColor;
        public double Atitude;
        public void Fly()
        {

        }
    }
    class Whale : Animal
    {
        public double WhaleLength;
        public double Whaleweight;
        public void SwimSpeed()
        {

        }
    }*/

    //**************************************************************************************

    /*// Access Modifiers (Encapsulation)
    class Program
    {
        static void Main(string[] args)
        {
            // any other class except the class itself and its child classes can access {internal, public} access modifiers
            Dog dog = new();
            dog.TrainAnimalInternal();
        }
    }
    class Animal
    {
        // The class members itself can access any access modifier into it
        private string privateVariable;
        public string publicVariable;
        protected string protectedVariable;
        internal string internalVariable;

        private void TrainAnimalPrivate() { }
        public void TrainAnimalPublic() { }
        protected void TrainAnimalProtected() { }
        internal void TrainAnimalInternal() { }
    }
    class Dog : Animal
    {
        // Child Classes can access {internal, protected, public} access modifiers
        Dog dog = new();
        void FeedDog() 
        {
            Console.WriteLine(dog.protectedVariable); // protected access modifier allows only calling inside the class itself and child classes themselves
        }
    }*/


    //**************************************************************************************

    /*// Polymorphism (virtual & override)
    class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[3];
            shapes[0] = new Shape();
            shapes[1] = new Circle();
            shapes[2] = new Triangle();
            foreach (Shape shape in shapes) // Note that new keyword used in Triangle class method itself didn't override correctly
            {
                shape.Draw();
            }
            Triangle triangle = new();
            triangle.Draw(); // Note that here it's changed correctly
        }
    }
    class Shape
    {
        public virtual void Draw() // virtual keyword states that this method will be overridden to do another block of code
        {
            Console.WriteLine("Basic Shape is created.");
        }
    }
    class Circle : Shape
    {
        public override void Draw() // This will override the whole method
        {
            Console.WriteLine("Circle is created.");
        }
    }
    class Triangle : Shape
    {
        public new void Draw()
        {
            Console.WriteLine("Triangle is created.");
        }
    }*/

    //**************************************************************************************

    /*// Abstraction (abstract & override)
    class Program
    {
        static void Main(string[] args)
        {
            // Shapes shape = new(); // Error can't create instances from abstract classes
            Line line = new();
            line.SayHello();
            line.Draw();
        }
    }
    abstract class Shapes
    {
        abstract public void Draw();
        public void SayHello()
        {
            Console.WriteLine("Hello from the abstract class!");
        }
    }
    class Line : Shapes
    {
        public override void Draw()
        {
            Console.WriteLine("Hello from line shape!");
        }
    }*/

    //**************************************************************************************

    /*// 1. Shape Area Calculator Exercise (Abstraction + Polymorphism)
    class Program
    {
        static void Main(string[] args)
        {
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);
            List<Shape> shapes = [ circle, rectangle ];
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.CalculateArea());
            }
        }
    }
    abstract class Shape
    {
        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();
    }

    class Circle : Shape
    {
        public double Radius { get; }
        public Circle(double radius) => Radius = radius >= 0 ? radius : throw new ArgumentOutOfRangeException(nameof(radius));
        public override double CalculateArea() => Math.PI * Radius * Radius;
        public override double CalculatePerimeter() => 2 * Math.PI * Radius;
    }

    class Rectangle : Shape
    {
        public double Height { get; }
        public double Width { get; }
        public Rectangle(double height, double width)
        {
            Height = height >= 0 ? height : throw new ArgumentOutOfRangeException(nameof(height));
            Width = width >= 0 ? width : throw new ArgumentOutOfRangeException(nameof(width));
        }

        public override double CalculateArea() => Height * Width;
        public override double CalculatePerimeter() => 2 * (Height + Width);
    }

    class Triangle : Shape
    {
        public double Base { get; }
        public double Height { get; }
        public double SideA { get; }
        public double SideC { get; }

        public Triangle(double @base, double height, double sideA, double sideC)
        {
            Base = @base >= 0 ? @base : throw new ArgumentOutOfRangeException(nameof(@base));
            Height = height >= 0 ? height : throw new ArgumentOutOfRangeException(nameof(height));
            SideA = sideA >= 0 ? sideA : throw new ArgumentOutOfRangeException(nameof(sideA));
            SideC = sideC >= 0 ? sideC : throw new ArgumentOutOfRangeException(nameof(sideC));
        }

        public override double CalculateArea() => 0.5 * Base * Height;
        public override double CalculatePerimeter() => Base + SideA + SideC;
    }*/

    //**************************************************************************************

    /*// RPG Character System Exercise (Inheritance, Polymorphism, Method Overriding)
    class Program
    {
        static void Main(string[] args)
        {
            List<Character> party = [new Warrior("Conan"), new Mage("Gandalf"), new Archer("Legolas")];
            foreach (Character hero in party)
            {
                Console.WriteLine($"\t*{hero.Name}*");
                hero.Attack();
                hero.UseSpecialAbility();
                Console.WriteLine();
            }
        }
    }
    abstract class Character
    {
        public string Name { get; private set; }
        public int Health { get; private set; }
        public int AttackPower { get; private set; }
        public List<string> Inventory { get; } = new List<string>();

        public Character(string name, int health, int attackPower)
        {
            Name = name;
            Health = health;
            AttackPower = attackPower;
        }

        public abstract void Attack();
        public virtual void UseSpecialAbility() => Console.WriteLine($"{Name} has no special ability.");

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
            if (Health == 0) Console.WriteLine($"{Name} has been defeated!");
        }

        public void AddItem(string item) => Inventory.Add(item);
        public void ShowInventory()
        {
            Console.WriteLine($"{Name}'s Inventory:");
            foreach (var item in Inventory) Console.WriteLine($"- {item}");
        }
    }

    class Warrior : Character
    {
        public Warrior(string name) : base(name, health: 150, attackPower: 20) { }

        public override void Attack() => Console.WriteLine($"{Name} slashes with a sword!");
        public override void UseSpecialAbility() => Console.WriteLine($"{Name} performs a whirlwind attack!");
    }

    class Mage : Character
    {
        public int Mana { get; private set; }

        public Mage(string name) : base(name, health: 80, attackPower: 30)
        {
            Mana = 100;
        }

        public override void Attack() => Console.WriteLine($"{Name} casts a fireball!");
        public override void UseSpecialAbility() => Console.WriteLine($"{Name} teleports away!");
    }

    class Archer : Character
    {
        public Archer(string name) : base(name, health: 100, attackPower: 25) { }

        public override void Attack() => Console.WriteLine($"{Name} shoots an arrow!");
        public override void UseSpecialAbility() => Console.WriteLine($"{Name} fires a volley of arrows!");
    }*/

    //**************************************************************************************

    /*// Array of objects
    class Program
    {
        static void Main(string[] args)
        {
            object[] arrayOfObjects = new object[3];
            arrayOfObjects[0] = new MyClass(4);
            arrayOfObjects[1] = "Hi";
            arrayOfObjects[2] = 1322;
            foreach (object item in arrayOfObjects)
            {
                if (item is MyClass) ((MyClass)item).Display(); // {is} keyword compares data_types
                else Console.WriteLine(item);
            }
        }
    }
    class MyClass
    {
        int x;
        public MyClass(int x)
        {
            this.x = x;
        }
        public void Display()
        {
            Console.WriteLine(x);
        }
    }*/

    //**************************************************************************************

    /*// Array of user-defined objects 
    class Program
    {
        static void Main(string[] args)
        {
            MyClass[] c = new MyClass[3];
            c[0] = new()
            {
                x = 123,
                name = "Hi"
            };
            c[1] = new();
            Console.WriteLine(c[0].name);
            Console.WriteLine(c[1].name);
            c[1].x = 123;
            Console.WriteLine(c[1].x);
            //Console.WriteLine(c[2].name); // Note that this causes an error as you didn't initialize the object yet
        }
    }
    class MyClass
    {
        public int x;
        public string name;
    }*/

    //**************************************************************************************

    /*// sealed classes
    /// <summary>
    ///     Sealed class is a class that can't be inherited
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {

        }
    }
    sealed class Animal
    {
        public int MyProperty { get; set; }
    }
    //class Dog : Animal
    //{
        // Note that there will be an error as we are trying to inherit from sealed class
    //}
*/

    //**************************************************************************************

    /*// sealed methods
    /// <summary>
    ///     sealed methods are used to prevent any method overloading in the feature 
    /// </summary>
    class BaseClass
    {
        public virtual void MyMethod()
        {
            Console.WriteLine("Base implementation");
        }
    }
    class DerivedClass : BaseClass
    {
        // Sealed override prevents further overrides
        public sealed override void MyMethod() // sealed method must be override
        {
            Console.WriteLine("Derived implementation");
        }
    }
    class FurtherDerived : DerivedClass
    {
        // This would cause a compile error:
        // public override void MyMethod() { }
    }*/

    //**************************************************************************************

    /*// Nested Classes
    class Program
    {
        static void Main(string[] args)
        {
            OutClass outer = new();
            Console.WriteLine(outer.MyProperty + OutClass.MyProperty1);
            OutClass.InClass inner = new();
            Console.WriteLine(inner.MyProperty + OutClass.InClass.MyProperty1);
        }
    }
    class OutClass
    {
        public int MyProperty { get; set; }
        public static int MyProperty1 { get; set; }
        public static void Print()
        {
            Console.WriteLine(InClass.MyProperty1); // Only static members in the inner class can be accessed in the outer class
            // Console.WriteLine(MyProperty2); // Note that even if the property is not duplicated in both inner and outer classes
                                               // but also can't be accessed without adding the prefix
        }

        public class InClass // Note that nested classes must be public to be visible out of the outer class
        {
            public int MyProperty { get; set; } // Note that even there are the same property in the outer class but doesn't give error as they are separate classes
            public static int MyProperty1 { get; set; }
            public static int MyProperty2 { get; set; }
        }
    }*/

    //**************************************************************************************

    /*// Indexer
    class Program
    {
        static void Main(string[] args)
        {
            Data data = new();
            data[0] = 5;
            Console.WriteLine(data[0]);
            data[19] = 18;
            Console.WriteLine(data[2]);
        }
    }
    class Data
    {
        List<int> numbers = [];
        public int this[int index]
        {
            get
            {
                try
                {
                    return numbers[index];
                }
                catch (ArgumentOutOfRangeException)
                {
                    return numbers[^1];
                }
            }
            set
            {
                if (index >= numbers.Count) numbers.Add(value);
                else numbers[index] = value;
            }
        }
    }*/

    //**************************************************************************************

    /*// Switch Expression
    class Program
    {
        static void Main(string[] args)
        {
            object obj = "Hello";
            string typeInfo = obj switch
            {
                int i => $"Integer: {i}",
                string s => $"String: {s}",
                null => "Null",
                _ => "Unknown type"
            };

            Console.WriteLine(typeInfo); // Output: "String: Hello"

            Console.WriteLine(obj switch
            {
                int i => $"It's an integer: {i}",
                string s => $"It's a string: '{s}'",
                null => "The object is null",
                _ => "Unknown type"
            });
        }
    }*/

    //**************************************************************************************

    /*// Indexers (another example)
    class Program
    {
        static void Main(string[] args)
        {
            Task task = new();
            task[0] = new();
            task[0].Title = "Bla Bla Bla";
            Console.WriteLine(task["last"].Title);
            Console.WriteLine(task[0].Title);
        }
    }
    class Task
    {
        List<Task> tasks = [];
        public string Title { get; set; }
        public Task this[int index, string title = null]
        {
            get
            {
                return tasks[index];
            }
            set
            {
                tasks.Add(new Task());
                Title = title;
            }
        }
        public Task this[string first_or_last]
        {
            get
            {
                return first_or_last switch
                {
                    "first" => tasks[0],
                    "last" => tasks[^1],
                    _ => throw new Exception($"{first_or_last} is not valid!")
                };
            }
        }
    }*/

    //**************************************************************************************

    /*// Operator Overloading
    class Program
    {
        static void Main(string[] args)
        {
            Ticket t1 = new(50);
            Ticket t2 = new(19);
            Console.WriteLine(t1 + t2);
        }
    }
    class Ticket
    {
        public double Price { get; set; }
        public Ticket(double price)
        {
            Price = price;
        }
        public static double operator + (Ticket t1, Ticket t2)
        {
            return t1.Price + t2.Price;
        }
    }
    public class Vector
    {
        public int X { get; set; }
        public int Y { get; set; }

        // Binary +
        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector { X = a.X + b.X, Y = a.Y + b.Y };
        }

        // Unary -
        public static Vector operator -(Vector v)
        {
            return new Vector { X = -v.X, Y = -v.Y };
        }

        // Equality operators (must be paired)
        public static bool operator ==(Vector a, Vector b)
        {
            return a?.X == b?.X && a?.Y == b?.Y;
        }

        public static bool operator !=(Vector a, Vector b)
        {
            return !(a == b);
        }

        // Comparison operators (must be paired)
        public static bool operator <(Vector a, Vector b)
        {
            return a.Magnitude() < b.Magnitude();
        }

        public static bool operator >(Vector a, Vector b)
        {
            return a.Magnitude() > b.Magnitude();
        }

        private double Magnitude()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        // Not Necessary to know what next 2 methods do currently
        public override bool Equals(object obj)
        {
            // Check for null and compare run-time types
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Vector v = (Vector)obj;
            return X == v.X && Y == v.Y;
        }

        // Proper GetHashCode implementation
        public override int GetHashCode()
        {
            // Use prime numbers to combine hash codes
            unchecked // Overflow is fine
            {
                int hash = 17;
                hash = hash * 23 + X.GetHashCode();
                hash = hash * 23 + Y.GetHashCode();
                return hash;
            }
        }
    }*/

    //**************************************************************************************

    /*// Structs
    class Program
    {
        static void Main(string[] args)
        {
            Data data = new(5);
            Console.WriteLine(data.x);
        }
    }
    struct Data
    {
        public int x { get; set; }
        public int y { get; set; }
        public Data(int x, int y = 4)
        {
            this.x = x;
        }
    }*/

    //**************************************************************************************

    /* // OOP Revision
    class Program
    {
        static void Main()
        {
            int speed1 = 100;
            int speed2 = 30;
            int speed3 = 60;
            int speed4 = 90;
            OOP car1 = new(speed1); // Object
            OOP car2 = new(car1);
            Console.WriteLine(car1.Speed);
            OOP.Print(car2);
            car1.Print();
            int[] arr = { 1, 2, 3, 4 };
            int[] arr2 = { 1, 2, 3, 4 };
            // Passing by reference VS by value
            car1.Swap(speed1, speed2, ref speed3, ref speed4, arr, arr2);
            Console.WriteLine("Speed1: " + speed1);
            Console.WriteLine("Speed2: " + speed2);
            Console.WriteLine();
            Console.WriteLine("Speed3: " + speed3);
            Console.WriteLine("Speed4: " + speed4);
            Console.WriteLine();
            Console.WriteLine(arr[0]);
            Console.WriteLine(arr2[0]);

            //**************************************************************************************

            object x = 5; // Boxing
            object y = 4;
            Console.WriteLine(Sum(x, y)); // UnBoxing

            //**************************************************************************************

            OuterClass outer = new(5);
            OuterClass.InnerClass inner = new(8);
            outer.Print();
            inner.Print();

            //**************************************************************************************

            OP o1 = new() { speed = 4 };
            OP o2 = new() { speed = 6 };
            Console.WriteLine((o1 + o2).speed);
        }
        static object Sum(object o, object x)
        {
            if (o is Int32)
            {
                return (int)o + (int)x; // UnBoxing
            }
            else if(o is double)
            {
                return (double)o + (double)x;
            }
            else
            {
                return -1;
            }
        }
    }

    class OOP // Class
    {
        public int Speed { get; set; } // Property
        public OOP(int speed) // Constructor
        {
            Speed = speed;
        }
        public OOP(OOP car) // Copy Constructor
        {
            Speed = car.Speed;
        }
        public static void Print(OOP car) // Static Keyword & Passing objects to methods as parameters
        {
            Console.WriteLine(car.Speed);
        }
        public void Print() // Instance member method
        {
            Console.WriteLine(Speed);
        }
        public void Swap(int speed1, int speed2, ref int speed3, ref int speed4, int[] arr, int[] arr2) // Passing by value
        {
            int temp = speed1;
            speed1 = speed2;
            speed2 = temp;
            temp = speed3;
            speed3 = speed4;
            speed4 = temp;
            arr[0] = 45;
            arr2 = new int[arr.Length];
            arr2[0] = 4;
        }
    }
    class OuterClass
    {
        public static int s { get; set; }
        public OuterClass(int l)
        {
            s = l;
        }
        public virtual void Print()
        {
            Console.WriteLine(InnerClass.MyProperty);
        }
        public class InnerClass
        {
            public static int MyProperty { get; set; }
            public InnerClass(int l)
            {
                MyProperty = l;
            }
            public void Print()
            {
                Console.WriteLine(s);
            }
        }
    }
    class Indexer
    {
        public int[] arr;
        public int[] this[params int[] nums]
        {
            get
            {
                return arr;
            }
            set
            {
                arr = new int[nums.Length];
                for (int i = 0; i < nums.Length; i++)
                {
                    arr[i] = nums[i];
                }
            }
        }
    }
    class OP
    {
        public int speed { get; set; }
        public static OP operator + (OP o1, OP o2)
        {
            return new() { speed = o1.speed + o2.speed };
        }
    }*/

    //**************************************************************************************

    /*// Operators Overloading
    class TestProgram
    {
        public static void Main()
        {
            Complex complex1 = new Complex(1, 2);
            Complex complex2 = new Complex(3, 4);
            Console.WriteLine("complex1 = {0}", complex1);
            Console.WriteLine("complex2 = {0} ", complex2);
            Complex complex3 = -complex1;
            Console.WriteLine("complex1 = {0} ", complex3);
            Console.WriteLine("complex1 + complex2 = {0}", complex1 + complex2);
            if (complex1 == complex2)
                Console.WriteLine("complex1 equals complex");
            else
                Console.WriteLine("complex1 does not equal complex2");
        }
    }
    public class Complex
    {
        public int real; 
        public int imaginary;
        public Complex(int real, int imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }
        public override string ToString()
        {
            if (imaginary >= 0)
            {
                return string.Format("{0} + j{1}", real, imaginary); 
            }
            else
            {
                return string.Format("{0} - j{1}", real, -imaginary);
            }
        }
        public static Complex operator - (Complex complex)
        {
            return new Complex(-complex.real, -complex.imaginary);
        }
        public static Complex operator + (Complex complex1, Complex complex2)
        {
            return new Complex(complex1.real + complex2.real, complex1.imaginary + complex1.imaginary);
        }
        public static implicit operator Complex(int thelnt)
        {
            return new Complex(thelnt, 0); 
        }
        public static explicit operator int(Complex complex)
        {
            return complex.real; 
        }
        public static bool operator == (Complex complex1, Complex complex2) {
            if (complex1.real == complex2.real && complex1.imaginary == complex2.imaginary)
            { 
                return true; 
            }
            return false;
        }
        public static bool operator != (Complex complex1, Complex complex2)
        {
            return !(complex1 == complex2); 
        }
        public override bool Equals(object? obj)//required when overloading
        {
            if (!(obj is Complex))
            {
                return false;
            }
            return this == (Complex)obj; 
        }
        public override int GetHashCode()
        { 
            return (int)Math.Sqrt(real * real + imaginary * imaginary); 
        }
    }*/

    //**************************************************************************************

    /*// DateTime 
    class Program
    {
        static void Main(string[] args)
        {
            DateTime day = DateTime.Now;
            Console.WriteLine(day.ToLongTimeString());
            while (true)
            {
                day = DateTime.Now;
                if (day.ToLongTimeString() == "9:54:00 AM")
                {
                    Console.WriteLine("Now It ran!");
                    break;
                }
            }
            string month = $"Year: {day: dddd (dd)/MMMM (MM)/yyyy h:m:s tt}";
            Console.WriteLine(month);
        }
    }*/

    //**************************************************************************************

    /*// using this keyword to call constructors
    class Program
    {
        static void Main(string[] args)
        {
            Student s = new("h", 4);
            s.Display();
        }
    }
    class Student
    {
        //public Student() : this("ABC", 5) // here an error will happen at the called constructor line as it can't call itself back
        //{
        //    Console.WriteLine("Parameterless Constructor");
        //}
        public Student()
        {
            Console.WriteLine("Parameterless Constructor");
        }
        public Student(string name) : this()
        {
            Console.WriteLine("Parameterized Constructor");
        }
        public Student(string x, int k) : this("ABC")
        {
            Console.WriteLine("Another Parameterized Constructor");
        }
        public void Display()
        {
            Console.WriteLine("Display method");
        }
    }*/

    //**************************************************************************************

    /*public class Program
    {
        public static void Main()
        {
            string[] testMessages = { "0000", "0001", "0111", "1010", "1111" };

            Console.WriteLine("Even Parity:");
            foreach (var msg in testMessages)
            {
                string fullMessage = ParityBitGenerator.AddParityBit(msg, ParityBitGenerator.ParityType.Even);
                Console.WriteLine($"{msg} -> {fullMessage}");
            }

            Console.WriteLine("\nOdd Parity:");
            foreach (var msg in testMessages)
            {
                string fullMessage = ParityBitGenerator.AddParityBit(msg, ParityBitGenerator.ParityType.Odd);
                Console.WriteLine($"{msg} -> {fullMessage}");
            }
        }
    }
    public class ParityBitGenerator
    {
        public enum ParityType { Even, Odd }

        public static int CalculateParity(string binaryMessage, ParityType parityType)
        {
            // Validate input
            if (string.IsNullOrEmpty(binaryMessage))
                throw new ArgumentException("Message cannot be null or empty");
            if (binaryMessage.Any(c => c != '0' && c != '1'))
                throw new ArgumentException("Message must contain only 0s and 1s");

            // Count the number of '1' bits
            int countOnes = binaryMessage.Count(c => c == '1');

            // Calculate parity based on type
            return parityType switch
            {
                ParityType.Even => (countOnes % 2 == 0) ? 0 : 1,
                ParityType.Odd => (countOnes % 2 == 0) ? 1 : 0,
                _ => throw new ArgumentException("Invalid parity type")
            };
        }

        public static string AddParityBit(string binaryMessage, ParityType parityType)
        {
            int parityBit = CalculateParity(binaryMessage, parityType);
            return binaryMessage + parityBit.ToString();
        }
    }*/

    //**************************************************************************************

    /*// operators overloading
    class TestProgram
    {
        public static void Main()
        {
            Complex complex1 = new Complex(1, 2);
            Complex complex2 = new Complex(3, 4);
            Console.WriteLine("complex1 = {0}", complex1);
            Console.WriteLine("complex2 = {0}", complex2);
            Complex complex3 = -complex1;
            Console.WriteLine("complex3 = {0}", complex3);
            Console.WriteLine("complex1 + complex2 = {0}", complex1 + complex2);
            if (complex1 == complex2)
            {
                Console.WriteLine("complex1 equals complex2");
            }
            else
            {
                Console.WriteLine("complex1 does not equal complex2");
            }
            Complex c = 5;
            Console.WriteLine(c);
        }
    }
    public class Complex
    {
        public int real; 
        public int imaginary;
       
        public Complex(int real, int imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }
        public override string ToString()
        {
            if (imaginary >= 0)
            {
                return string.Format("{0} + j{1}", real, imaginary);
            }
            else
            {
                return string.Format("{0} - j{1}", real, -imaginary);
            }
        }
        public static Complex operator -(Complex complex)
        {
            return new Complex(-complex.real, -complex.imaginary);
        }
        public static Complex operator +(Complex complex1, Complex complex2)
        {
            return new Complex(complex1.real + complex2.real, complex1.imaginary + complex2.imaginary);
        }

        public static implicit operator Complex(int theInt)
        {
            return new Complex(theInt, 0);
        }
        public static explicit operator int(Complex complex)
        {
            return complex.real;
        }

        public static bool operator ==(Complex complex1, Complex complex2)
        { 
            if (complex1.real == complex2.real && complex1.imaginary == complex2.imaginary)
            {
                return true;
            }
            return false;
        }

        //Must overload != when overloading == and vice versa
        public static bool operator !=(Complex complex1, Complex complex2)
        {
            return (complex1 == complex2);
        }

        // Note that return type of Equal method must be bool to match overridden Equal method return type
        public override bool Equals(object obj)//required in old C# versions when overloading ==
        { 
            if (!(obj is Complex))
            {
                return false;
            }
            return this == (Complex)obj;
        }

        //Note that return type of GetHashCode must be int to match overridden GetHashCode method return type
        public override int GetHashCode()//required in old C# versions when overloading ==
        {
            return (int)Math.Sqrt(real * real + imaginary * imaginary);
        }
    }*/

    //**************************************************************************************

    /*// DateTime, DateOnly, TimeOnly
    class Program
    {
        static void Main(string[] args)
        {
            DateTime DateAndTimeNow = DateTime.Now;
            DateTime dateTime = new(2025, 5, 28);
            Console.WriteLine($"Date & Time Now:{DateAndTimeNow: d(dddd)/M(MMMM)/yyy h:m:s tt}");
            Console.WriteLine($"Custom Date & Time: {dateTime.DayOfWeek}");
            TimeSpan DifferenceBetweenNowAndCustomDateAndTime = DateAndTimeNow - dateTime;
            Console.WriteLine($"Difference Between Now And Custom Date And Time: {DifferenceBetweenNowAndCustomDateAndTime.Days}");

            Console.WriteLine("-------------------------");

            DateOnly dateOnly = new(2025, 5, 29);
            Console.WriteLine($"Custom Date:{dateOnly: d/M/yyy}");
            DateOnly dateNow  = DateOnly.FromDateTime(DateTime.Now);
            Console.WriteLine("Date Now Year after adding 4: " + dateNow.AddYears(4).Year);
            //TimeSpan DifferenceBetweenNowAndCustomDate = dateOnly - dateNow; //This will produce an error (Dates can't be subtracted from each other)
            //Console.WriteLine($"Difference Between Now And Custom Date And Time: {DifferenceBetweenNowAndCustomDate.Days}");

            Console.WriteLine("-------------------------");

            TimeOnly timeOnly = new(4, 25, 30, 999, 999);
            Console.WriteLine(timeOnly.Microsecond);
            TimeOnly eventIn = new(8, 0, 20);
            TimeOnly eventOut = new(20, 0, 0);
            TimeSpan TimeElapsed = eventOut - eventIn;
            Console.WriteLine($"Time Elapsed: {TimeElapsed}");
        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {
            Boy b1 = new() { name = "Khalid", age = 15 };
            Boy b2 = new() { name = "Kareem", age = 18 };
            b1[0] = "Khalid";
            Console.WriteLine(b2 + b1);
            Console.WriteLine(b2 - b1);
            Console.WriteLine(~1000);
            Console.WriteLine(9.556 % 1);

        }
        static void Swap(Boy b1, Boy b2)
        {
            (b2.name, b1.name) = (b1.name, b2.name);
        }
    }
    abstract class Person
    {
        string[] persons = new string[3];
        public string name;
        public int age;
        public string this[int i]
        {
            get
            {
                return persons[i];
            }
            set
            {
                persons[i] = value;
            }
        }
    }
    class Boy : Person
    {
        public static int operator + (Boy b1, Boy b2)
        {
            return b1.age + b2.age;
        }
        public static int operator + (Boy b1, int b2)
        {
            return b1.age + b2;
        }
        public static int operator - (Boy b1, Boy b2)
        {
            return b1.age - b2.age;
        }
        public static bool operator == (Boy b1, Boy b2)
        {
            return b1.age == b2.age;
        }
        public static bool operator != (Boy b1, Boy b2)
        {
            return b1.age != b2.age;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Boy)
                return this == (Boy)obj;
            return false;
        }
        public override int GetHashCode()
        {
            return age;
        }
        public static int operator * (Boy b1, Boy b2)
        {
            return b1.age * b2.age;
        }
        public static int operator / (Boy b1, Boy b2)
        {
            return b1.age / b2.age;
        }
        public static bool operator > (Boy b1, Boy b2)
        {
            return b1.age > b2.age;
        }
        public static bool operator < (Boy b1, Boy b2)
        {
            return b1.age < b2.age;
        }
        public static bool operator >= (Boy b1, Boy b2)
        {
            return b1.age >= b2.age;
        }
        public static bool operator <= (Boy b1, Boy b2)
        {
            return b1.age <= b2.age;
        }
        public static Boy operator ++ (Boy boy)
        {
            boy.age++;
            return boy;
        }
        public static Boy operator -- (Boy boy)
        {
            boy.age--;
            return boy;
        }
        public static bool operator ! (Boy boy)
        {
            return boy.age == 0;
        }
        public static bool operator ~ (Boy boy)
        {
            return boy.age != 0;
        }
    }*/

    //**************************************************************************************

    class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person();
            person.Speak();
            Student st1 = new Student();
            st1.Speak();
            st1.age = 5;
            Person st2 = new Student();
            st2.Speak();
            OuterClass outerClass = new(5);
            Console.WriteLine(OuterClass.s);
            OuterClass.InnerClass innerClass = new(5);
            Console.WriteLine(OuterClass.s);
            person = 5;
            Console.WriteLine(person.age);
            OuterClass.InnerClass.MyProperty = 5;
            int[] x = [5];
            int[] objects = new int[5];
            objects = x;
            Console.WriteLine(objects[0]);
            x[0] = 50;
            Console.WriteLine(objects[0]);
            //OuterClass.InnerClass.s = 5;
            In i = new(5);
            i.Print();
            int num = int.Parse("650,123", NumberStyles.Integer | NumberStyles.AllowThousands, new CultureInfo("en-US"));
            Console.WriteLine(num);
        }
    }
    class OuterClass
    {
        public static int s { get; set; }
        public virtual int d { get; set; }
        public OuterClass(int l)
        {
            s = l;
        }
        public virtual void Print()
        {
            Console.WriteLine(InnerClass.MyProperty);
        }
        public class InnerClass
        {
            public static int MyProperty { get; set; }
            public InnerClass(int l) : base()
            {
                s = 20;
            }
            public void Print()
            {
                Console.WriteLine(s);
            }
        }
    }
    class Out : OuterClass
    {
        public override int d { get; set; }
        public Out(int l) : base(l)
        {
            
        }
        public override sealed void Print()
        {
            Console.WriteLine("Out");
        }

    }
    class In : Out
    {
        public In(int l) : base(l)
        {

        }
    }
    class Person : IPerson
    {
        string name;
        public int age;
        public void Speak()
        {
            Console.WriteLine("Person is speaking!");
        }
        public Person()
        {
            Console.WriteLine("Person");
        }
        public static bool operator true(Person p1)
        {
            return true;
        }
        public static bool operator false(Person p1)
        {
            return false;
        }
        public static implicit operator Person(int age)
        {
            return new Person() { age = age };
        }
        public static explicit operator int(Person person)
        {
            return person.age;
        }
    }
    class Student : Person
    {
        public int age;
        public void Speak()
        {
            Console.WriteLine("Student is speaking!");
        }
        public static void Run()
        {
            Console.WriteLine("Student is running!");
        }
        public Student()
        {
            Console.WriteLine("Student");
        }
    }
    interface IPerson
    {
        void Play()
        {
            Console.WriteLine("HI");
        }
        void Run()
        {
            Console.WriteLine();
        }
        void Speak();
    }
    

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

    /*class Program
    {
        static void Main(string[] args)
        {

        }
    }*/

    //**************************************************************************************

}
