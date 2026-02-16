using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCity.Models
{
    public class DailyUsage
    {
        public DateTime Date { get; set; }

        private double _workingHours;
        public double WorkingHours
        {
            get { return _workingHours; }
            set
            {
                if (value < 0 || value > 24)
                    throw new ArgumentException("Working hours must be between 0 and 24");
                _workingHours = value;
            }
        }

        public double HeaterValue { get; set; }

        public DailyUsage(DateTime date, double workingHours, double heaterValue)
        {
            Date = date;
            WorkingHours = workingHours;
            HeaterValue = heaterValue;
        }
    }
}
