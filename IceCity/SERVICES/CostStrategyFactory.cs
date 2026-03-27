using IceCity.STRATEGIES;
using System;

namespace IceCity.SERVICES
{
    public interface ICostStrategyFactory
    {
        ICostCalculationStrategy CreateStrategy(string type);
    }

    public class CostStrategyFactory : ICostStrategyFactory
    {
        public ICostCalculationStrategy CreateStrategy(string type)
        {
            if (type == "electric")
                return new ElectricCostStrategy();

            if (type == "gas")
                return new GasCostStrategy();

            if (type.ToLower() == "solar")
                return new SolarCostStrategy();

            throw new Exception("Invalid type");


        }
    }
}
