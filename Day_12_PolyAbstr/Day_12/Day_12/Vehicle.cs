using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public abstract class Vehicle
    {
        public string Name { get; set; }
        public int Speed { get; set; }
        public int Capacity { get; set; }

        protected Vehicle(string name, int speed, int capacity)
        {
            Name = name;
            Speed = speed;
            Capacity = capacity;
        }

        public abstract void DisplayInfo();
    }
}
