using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public static class Menu
    {
        public static void DisplayMainMenu()
        {
            Console.WriteLine("Select a vehicle category:");
            foreach (var category in Enum.GetValues(typeof(VehicleCategories.VehicleCategory)))
            {
                Console.WriteLine($"- {category}");
            }
        }

        public static void DisplayMilitaryMenu()
        {
            Console.WriteLine("Select a specific military vehicle:");
            foreach (var vehicle in Enum.GetValues(typeof(VehicleCategories.MilitaryVehicles)))
            {
                Console.WriteLine($"- {vehicle}");
            }
        }

        public static void DisplayConsumerMenu()
        {
            Console.WriteLine("Select a specific consumer vehicle:");
            foreach (var vehicle in Enum.GetValues(typeof(VehicleCategories.ConsumerVehicles)))
            {
                Console.WriteLine($"- {vehicle}");
            }
        }

        public static void DisplayPublicMenu()
        {
            Console.WriteLine("Select a specific public vehicle:");
            foreach (var vehicle in Enum.GetValues(typeof(VehicleCategories.PublicVehicles)))
            {
                Console.WriteLine($"- {vehicle}");
            }
        }

        public static void DisplaySportsMenu()
        {
            Console.WriteLine("Select a specific sports vehicle:");
            foreach (var vehicle in Enum.GetValues(typeof(VehicleCategories.SportsVehicles)))
            {
                Console.WriteLine($"- {vehicle}");
            }
        }
    }
}