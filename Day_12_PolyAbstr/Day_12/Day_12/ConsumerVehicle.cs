using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public class ConsumerVehicle : Vehicle
    {
        public string FuelType { get; set; }

        public ConsumerVehicle(string name, int speed, int capacity, string fuelType)
            : base(name, speed, capacity)
        {
            FuelType = fuelType;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Consumer Vehicle] Name: {Name}, Speed: {Speed} km/h, Capacity: {Capacity} persons, Fuel: {FuelType}");
        }
    }
}
