namespace Learning_Beginner_Level
{
    //*************************************************************************************

    /*// DateTime
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime time = DateTime.Now;
            Console.WriteLine($"Date now is: {time:yyyy-MM dddd h:mm:ss tt}"); // This way to type helps a lot
            DateTime myTime = new(2025, 4, 29, 18, 42, 20);
            Console.WriteLine(string.Format("Date is: {0:yyyy-MM dddd H:mm:sss}", myTime));
            Console.WriteLine("Year: {0}", myTime.Year);
            Console.WriteLine("Year: {0}", myTime.AddYears(2).Year);
        }
    }*/

    //*************************************************************************************

    /*// DateOnly
    internal class Program
    {
        static void Main(string[] args)
        {
            DateOnly date = new(2025, 4, 29);
            Console.WriteLine("Date: " + date);
            Console.WriteLine("Year: " + date.Year);
            Console.WriteLine("Date: " + date.AddMonths(3).AddYears(10));
            DateOnly dateNow = DateOnly.FromDateTime(DateTime.Now); // Only way to get date only in current time
            Console.WriteLine(dateNow);
        }
    }*/

    //*************************************************************************************

    /*// TimeOnly
    internal class Program
    {
        static void Main(string[] args)
        {
            TimeOnly time = new(6, 4, 29);
            Console.WriteLine("Time: " + time);
            Console.WriteLine("Hour: " + time.Hour);
            Console.WriteLine("Time: " + time.AddHours(3).AddMinutes(10));
            TimeOnly timeNow = TimeOnly.FromDateTime(DateTime.Now); // Only way to get date only in current time
            Console.WriteLine("Time Now: " + timeNow);
            TimeSpan span = timeNow - time;
            Console.WriteLine("Duration: " + span.TotalHours);
        }
    }*/

    //*************************************************************************************

    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime time1 = new(year: 2026, month: 5, day: 30, hour: 4, minute: 23, second: 40);
            DateTime time2 = new(year: 2025, month: 4, day: 30, hour: 3, minute: 20, second: 40);
            TimeSpan duration = time1 - time2;
            Console.WriteLine("\t\t--- Duration between two different times ---");
            Console.WriteLine($"       dd/MM/yyy  hh:mm:ss tt");
            Console.WriteLine($"time1:{time1: dd/MM/yyy hh:mm:ss tt}");
            Console.WriteLine($"time2:{time2: dd/MM/yyy hh:mm:ss tt}\n");
            
            // Date Duration
            if (duration >= TimeSpan.Parse("365"))
            {
                Console.WriteLine("Years: " + duration.Days / 365);
                duration = TimeSpan.FromDays(duration.Days % 365) + (duration - TimeSpan.FromDays(duration.Days));
            }
            else Console.WriteLine("Years: 0");

            if (duration >= TimeSpan.Parse("30"))
            {
                Console.WriteLine("Months: " + duration.Days / 30);
                duration = TimeSpan.FromDays(duration.Days % 30) + (duration - TimeSpan.FromDays(duration.Days));
            }
            else Console.WriteLine("Months: 0");

            if (duration > TimeSpan.Parse("0")) Console.WriteLine("Days: " + duration.Days);
            else Console.WriteLine("Days: 0");

            // Time Duration
            Console.WriteLine("Hours: " + duration.Hours);
            Console.WriteLine("Minutes: " + duration.Minutes);
            Console.WriteLine("Seconds: " + duration.Seconds);
        }
    }

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************

    /*internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }*/

    //*************************************************************************************
}
