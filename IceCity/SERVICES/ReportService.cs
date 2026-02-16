using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IceCity.Models;


namespace IceCity.Services
{
    public class ReportService
    {
        private CalculationService _calculationService;

        public ReportService()
        {
            _calculationService = new CalculationService();
        }

        public string GenerateReport(House house)
        {
            double workingTime = _calculationService
                .CalculateTotalWorkingTime(house.DailyUsages);

            double medianValue = _calculationService
                .CalculateMedianHeaterValue(house.DailyUsages);

            double averageCost = _calculationService
                .CalculateMonthlyAverageCost(medianValue, workingTime);

            return $"Owner: {house.Owner.Name}\n" +
                   $"Address: {house.Address}\n" +
                   $"Total Working Hours: {workingTime}\n" +
                   $"Median Heater Value: {medianValue}\n" +
                   $"Monthly Average Cost: {averageCost}";
        }
    }
}
