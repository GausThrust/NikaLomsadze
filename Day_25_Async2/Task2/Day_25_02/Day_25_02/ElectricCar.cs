using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_25_02
{
    internal class ElectricCar
    {
        public int BataryLevel { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }

        public async Task Charge()
        {
            while (BataryLevel < 100)
            {
                await Task.Delay(10000);
                BataryLevel += 5;
            }
        }
    }
}
