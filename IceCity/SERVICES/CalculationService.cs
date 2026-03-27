using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IceCity.Models;
using IceCity.SERVICES;


namespace IceCity.Services
{
    public class CalculationService
    {
        private readonly ICostStrategyFactory _factory;

        public CalculationService(ICostStrategyFactory factory)
        {
            _factory = factory;
        }

        public double Calculate(double heaterValue, double workingTime, string type)
        {
            var strategy = _factory.CreateStrategy(type);
            return strategy.CalculateCost(heaterValue, workingTime);
        }
    }
}
