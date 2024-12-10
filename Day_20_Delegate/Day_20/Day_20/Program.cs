namespace Day_20
{
    using System;

    class TemperatureMonitor
    {
        public event Action<double> CriticalTemperatureDetected;

        public void CheckTemperature(double temperature)
        {
            if (temperature < 0 || temperature > 40)
            {
                CriticalTemperatureDetected?.Invoke(temperature);
            }
        }
    }

    class TemperatureAlert
    {
        public void OnCriticalTemperature(double temperature)
        {
            Console.WriteLine($"Alert! Critical temperature detected: {temperature}°C");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TemperatureMonitor monitor = new TemperatureMonitor();
            TemperatureAlert alert = new TemperatureAlert();

            // Subscribe to the CriticalTemperatureDetected event
            monitor.CriticalTemperatureDetected += alert.OnCriticalTemperature;

            Console.WriteLine("Enter temperatures to monitor. Type 'exit' to stop.");

            while (true)
            {
                Console.Write("Enter a temperature (or 'exit' to quit): ");
                string input = Console.ReadLine();

                if (input?.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the program...");
                    break;
                }

                if (double.TryParse(input, out double temperature))
                {
                    monitor.CheckTemperature(temperature);
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid temperature.");
                }
            }
        }
    }


}
