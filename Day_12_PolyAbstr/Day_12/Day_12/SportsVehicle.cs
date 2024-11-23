using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_12
{
    public class SportsVehicle : Vehicle
    {
        public string TerrainType { get; set; }

        public SportsVehicle(string name, int speed, int capacity, string terrainType)
            : base(name, speed, capacity)
        {
            TerrainType = terrainType;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Sports Vehicle] Name: {Name}, Speed: {Speed} km/h, Capacity: {Capacity} persons, Terrain: {TerrainType}");
        }
    }

}
