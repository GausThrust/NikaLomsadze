using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public static class VehicleFactory
    {
        public static MilitaryVehicle CreateMilitaryVehicle()
        {
            Console.Write("Enter vehicle name: ");
            var name = Console.ReadLine();

            Console.Write("Enter speed: ");
            var speed = int.Parse(Console.ReadLine());

            Console.Write("Enter capacity: ");
            var capacity = int.Parse(Console.ReadLine());

            Console.Write("Enter weapon type: ");
            var weaponType = Console.ReadLine();

            return new MilitaryVehicle(name, speed, capacity, weaponType);
        }

        public static ConsumerVehicle CreateConsumerVehicle()
        {
            Console.Write("Enter vehicle name: ");
            var name = Console.ReadLine();

            Console.Write("Enter speed: ");
            var speed = int.Parse(Console.ReadLine());

            Console.Write("Enter capacity: ");
            var capacity = int.Parse(Console.ReadLine());

            Console.Write("Enter fuel type: ");
            var fuelType = Console.ReadLine();

            return new ConsumerVehicle(name, speed, capacity, fuelType);
        }

        public static PublicVehicle CreatePublicVehicle()
        {
            Console.Write("Enter vehicle name: ");
            var name = Console.ReadLine();

            Console.Write("Enter speed: ");
            var speed = int.Parse(Console.ReadLine());

            Console.Write("Enter capacity: ");
            var capacity = int.Parse(Console.ReadLine());

            Console.Write("Is the vehicle electric? (yes/no): ");
            var isElectricInput = Console.ReadLine();
            bool isElectric = isElectricInput?.ToLower() == "yes";

            return new PublicVehicle(name, speed, capacity, isElectric);
        }

        public static SportsVehicle CreateSportsVehicle()
        {
            Console.Write("Enter vehicle name: ");
            var name = Console.ReadLine();

            Console.Write("Enter speed: ");
            var speed = int.Parse(Console.ReadLine());

            Console.Write("Enter capacity: ");
            var capacity = int.Parse(Console.ReadLine());

            Console.Write("Enter terrain type (e.g., Road, OffRoad): ");
            var terrainType = Console.ReadLine();

            return new SportsVehicle(name, speed, capacity, terrainType);
        }
    }

}
