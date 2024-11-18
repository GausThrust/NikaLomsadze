using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public class MilitaryVehicle : Vehicle
    {
        public string WeaponType { get; set; }

        public MilitaryVehicle(string name, int speed, int capacity, string weaponType)
            : base(name, speed, capacity)
        {
            WeaponType = weaponType;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Military Vehicle] Name: {Name}, Speed: {Speed} km/h, Capacity: {Capacity} soldiers, Weapon: {WeaponType}");
        }
    }
}
