using IceCity.Services;
using IceCity.SERVICES;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IceCity
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string ownerName = GetOwnerName();

            List<double> heaterValues = GetHeaterValues();

            List<double> hoursPerDay = GetWorkingHours();

            double workingTime = CalculateTotalWorkingTime(hoursPerDay);

            double medianHeaterValue = CalculateMedianHeaterValue(heaterValues);

            Console.Write("Enter heater type (electric/gas/solar): ");
            string type = Console.ReadLine();

            var factory = new CostStrategyFactory();
            var service = new CalculationService(factory);

            double averageCost = service.Calculate(medianHeaterValue, workingTime, type);

            PrintResult(ownerName, averageCost);

            WeatherService weather = new
            WeatherService();
            await weather.GetWeather();
        }

        
        static string GetOwnerName()
        {
            Console.Write("Enter Owner Name: ");
            return Console.ReadLine();
        }

       
        static List<double> GetHeaterValues()
        {
            List<double> heaters = new List<double>();

            for (int i = 0; i < 30; i++)
            {
                double value;

                while (true)
                {
                    Console.Write("Enter heater value for day " + (i + 1) + ": ");
                    value = Convert.ToDouble(Console.ReadLine());

                    if (value > 0)
                        break;

                    Console.WriteLine("Heater value must be positive. Try again.");
                }

                heaters.Add(value);
            }

            return heaters;
        }

        
        static List<double> GetWorkingHours()
        {
            List<double> hours = new List<double>();

            for (int i = 0; i < 30; i++)
            {
                double value;

                while (true)
                {
                    Console.Write("Enter working hours for day " + (i + 1) + ": ");
                    value = Convert.ToDouble(Console.ReadLine());

                    if (value >= 0 && value <= 24)
                        break;

                    Console.WriteLine("Hours must be between 0 and 24. Try again.");
                }

                hours.Add(value);
            }

            return hours;
        }

        
        static double CalculateTotalWorkingTime(List<double> hours)
        {
            double sum = 0;

            for (int i = 0; i < hours.Count; i++)
            {
                sum += hours[i];
            }

            return sum;
        }

        
        static double CalculateMedianHeaterValue(List<double> heaters)
        {
            BubbleSort(heaters);

            int middleIndex = heaters.Count / 2;

            return heaters[middleIndex];
        }

        
        static void BubbleSort(List<double> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j] > list[j + 1])
                    {
                        double temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        
        static double CalculateMonthlyAverageCost(double medianValue, double workingTime)
        {
            double ratio = workingTime / (24 * 30);
            return medianValue * ratio;
        }

        
        static void PrintResult(string ownerName, double averageCost)
        {
            Console.WriteLine("Owner: " + ownerName);
            Console.WriteLine("Monthly Average Heating Cost: " + averageCost);
        }
    }
}
