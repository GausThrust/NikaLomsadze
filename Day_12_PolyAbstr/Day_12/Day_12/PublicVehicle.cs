using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public class PublicVehicle : Vehicle
    {
        public bool IsElectric { get; set; }

        public PublicVehicle(string name, int speed, int capacity, bool isElectric)
            : base(name, speed, capacity)
        {
            IsElectric = isElectric;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Public Vehicle] Name: {Name}, Speed: {Speed} km/h, Capacity: {Capacity} passengers, Electric: {IsElectric}");
        }
    }
}

