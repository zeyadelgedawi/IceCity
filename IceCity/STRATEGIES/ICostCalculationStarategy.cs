using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCity.STRATEGIES
{
    public interface ICostCalculationStrategy
    {
        double CalculateCost(double heaterValue, double workingTime);
    }
}
