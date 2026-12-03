namespace Tests_by_Structured_Programming
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cities = { "Cairo", "Alexandria", "Luxor", "Aswan", "Sharm El Sheikh" };
            double[] temperatures_Celsius = { 28, 26, 35, 38, 30 };
            double[] temperatures_Kelvin = new double[temperatures_Celsius.Length];
            for (int i = 0; i < temperatures_Celsius.Length; i++) 
                temperatures_Kelvin[i] = temperatures_Celsius[i] + 273.15;
            int[] humidity = { 65, 70, 40, 30, 55 };
            string[] conditions = { "Sunny", "Partly Cloudy", "Clear Sky", "Very Hot", "Sunny" };

            Console.WriteLine("=== Egypt Weather Forecast ===");
            Console.WriteLine("Please Choose on of the following cities:");
            foreach (string city in cities)
            {
                Console.WriteLine("-" + city);
            }
            Console.Write("\nEnter city name:\n\t>>> ");
            string inputCity = Console.ReadLine();
            switch (inputCity.ToLower())
            {
                case "alex":
                    inputCity = "Alexandria";
                    break;
                case "sharm":
                    inputCity = "Sharm El Sheikh";
                    break;
                default:
                    break;
            }
            for (int i = 0; i < cities.Length; i++)
            {
                if (cities[i].Equals(inputCity, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nWeather in {cities[i]}:");
                    Console.WriteLine($"- Temperature in Celsius: {temperatures_Celsius[i]}°C");
                    Console.WriteLine($"- Temperature in Kelvin: {temperatures_Kelvin[i]} K");
                    Console.WriteLine($"- Humidity: {humidity[i]}%");
                    Console.WriteLine($"- Conditions: {conditions[i]}");
                    return;
                }
            }
            Console.WriteLine($"{inputCity} not found in database.");
        }
    }
}
