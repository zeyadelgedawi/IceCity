using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IceCity.Models;


namespace IceCity.Services
{
    public class CalculationService
    {
        public double CalculateTotalWorkingTime(List<DailyUsage> usages)
        {
            return usages.Sum(u => u.WorkingHours);
        }

        public double CalculateMedianHeaterValue(List<DailyUsage> usages)
        {
            var ordered = usages
                .Select(u => u.HeaterValue)
                .OrderBy(v => v)
                .ToList();

            int count = ordered.Count;

            if (count % 2 == 0)
                return (ordered[count / 2 - 1] + ordered[count / 2]) / 2;
            else
                return ordered[count / 2];
        }

        public double CalculateMonthlyAverageCost(double medianValue, double workingTime)
        {
            double ratio = workingTime / (24 * 30);
            return medianValue * ratio;
        }
    }
}
