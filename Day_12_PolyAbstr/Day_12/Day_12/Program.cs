using static Day_12.VehicleCategories;

namespace Day_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu.DisplayMainMenu();
            var categoryInput = Console.ReadLine();
            if (!Enum.TryParse(categoryInput, out VehicleCategory category))
            {
                Console.WriteLine("Invalid category selected!");
                return;
            }

            switch (category)
            {
                case VehicleCategory.Military:
                    Menu.DisplayMilitaryMenu();
                    var militaryVehicle = VehicleFactory.CreateMilitaryVehicle();
                    militaryVehicle.DisplayInfo();
                    break;
                case VehicleCategory.Consumer:
                    Menu.DisplayConsumerMenu();
                    var consumerVehicle = VehicleFactory.CreateConsumerVehicle();
                    consumerVehicle.DisplayInfo();
                    break;
                case VehicleCategory.Public:
                    Menu.DisplayConsumerMenu();
                    var PublicVehicle = VehicleFactory.CreatePublicVehicle();
                    PublicVehicle.DisplayInfo();
                    break;
                case VehicleCategory.Sports:
                    Menu.DisplayConsumerMenu();
                    var SportsVehicle = VehicleFactory.CreateSportsVehicle();
                    SportsVehicle.DisplayInfo();
                    break;
            }
        }
    }
}
