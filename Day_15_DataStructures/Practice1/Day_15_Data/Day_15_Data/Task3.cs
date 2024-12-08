using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_15_Data
{
    public class Task3
    {
        static(double Distance, double MidpointX, double MidpointY) CalculateDetails((double x, double y) point1, (double x, double y) point2)
        {
            double distance = Math.Sqrt(Math.Pow(point2.x - point1.x, 2) + Math.Pow(point2.y - point1.y, 2));
            double midpointX = (point1.x + point2.x) / 2;
            double midpointY = (point1.y + point2.y) / 2;
            return (distance, midpointX, midpointY);
        }

        static void Main()
        {
            var point1 = (x: 1.0, y: 2.0);
            var point2 = (x: 4.0, y: 6.0);
            var result = CalculateDetails(point1, point2);
            Console.WriteLine($"Distance: {result.Distance}, Midpoint: ({result.MidpointX}, {result.MidpointY})");
        }
    }
}
