using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCity.STRATEGIES
{
    public class GasCostStrategy :ICostCalculationStrategy
    {
            public double CalculateCost(double heaterValue, double workingTime)
            {
                return heaterValue * workingTime * 0.8;
            }
        
    }
}
