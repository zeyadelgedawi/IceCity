using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCity.Models
{
    public class Owner
    {
        public string Name { get; set; }
        public List<House> Houses { get; set; }

        public Owner(string name)
        {
            Name = name;
            Houses = new List<House>();
        }

        public void AddHouse(House house)
        {
            Houses.Add(house);
        }
    }
}
