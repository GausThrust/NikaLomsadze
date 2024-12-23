using System.Diagnostics;

namespace Day_25_02
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            List<ElectricCar> cars = new List<ElectricCar>()
            {
                new ElectricCar(), new ElectricCar(), new ElectricCar(), new ElectricCar(), new ElectricCar(),
                new ElectricCar(), new ElectricCar(), new ElectricCar(), new ElectricCar(), new ElectricCar(),
            };


            Stopwatch s = new Stopwatch();
            s.Start();

            await ChargeAllCars(cars);

            s.Stop();

            Console.WriteLine(s.Elapsed.TotalSeconds);


        }

        static async Task ChargeAllCars(IEnumerable<ElectricCar> cars)
        {
            var chargingTasks = cars.Select(car => car.Charge()).ToList();
            await Task.WhenAll(chargingTasks);
        }
    }
}
