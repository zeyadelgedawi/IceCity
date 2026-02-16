using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCity.Models
{
    public class House
    {
        public string Address { get; set; }
        public Owner Owner { get; set; }

        public List<HeaterBase> Heaters { get; set; }
        public List<DailyUsage> DailyUsages { get; set; }

        public House(string address, Owner owner)
        {
            Address = address;
            Owner = owner;
            Heaters = new List<HeaterBase>();
            DailyUsages = new List<DailyUsage>();
        }

        public void AddHeater(HeaterBase heater)
        {
            Heaters.Add(heater);
        }

        public void AddDailyUsage(DailyUsage usage)
        {
            DailyUsages.Add(usage);
        }
    }
}
