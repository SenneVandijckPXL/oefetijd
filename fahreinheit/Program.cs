using System.ComponentModel.Design;

namespace fahreinheit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Temperatuur in °F");
            string input = Console.ReadLine();
            if (double.TryParse(input, out double fahrenheit)) 
            {
                double celcius = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"Temperatuur in °C: {celcius:F2}");
            }
            else
            {
                Console.WriteLine("Dit is geen geldig getal");
            }
        }


    }
}
