using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    public class Ship
    {
        public int Size { get; private set; }
        public string Name { get; private set; }
        private List<(int, int)> Positions = new List<(int, int)>();

        public Ship(int size, string name)
        {
            Size = size;
            Name = name;
        }

        public void Place(int startRow, int startCol, char direction)
        {
            int dx = direction == 'H' ? 0 : 1;
            int dy = direction == 'H' ? 1 : 0;

            for (int i = 0; i < Size; i++)
                Positions.Add((startRow + i * dx, startCol + i * dy));
        }

        public void Hit(int row, int col)
        {
            Positions.Remove((row, col));
        }

        public bool IsSunk() => Positions.Count == 0;
    }

}
