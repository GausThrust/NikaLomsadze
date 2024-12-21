using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    public class Board
    {
        private const int Size = 10;
        private char[,] Grid = new char[Size, Size];
        private List<Ship> Ships = new List<Ship>();

        public Board()
        {
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    Grid[i, j] = '.';
        }

        public void PlaceShip(Ship ship, string start, char direction)
        {
            (int row, int col) = ParseCoordinates(start);
            int dx = direction == 'H' ? 0 : 1;
            int dy = direction == 'H' ? 1 : 0;

            for (int i = 0; i < ship.Size; i++)
            {
                int x = row + i * dx;
                int y = col + i * dy;

                if (x < 0 || y < 0 || x >= Size || y >= Size || Grid[x, y] != '.')
                    throw new InvalidOperationException($"Cannot place {ship.Name}: Invalid position.");
            }

            for (int i = 0; i < ship.Size; i++)
            {
                int x = row + i * dx;
                int y = col + i * dy;
                Grid[x, y] = 'S';
            }

            
            ship.Place(row, col, direction);
            Ships.Add(ship);

            Console.WriteLine($"{ship.Name} placed successfully.");
        }




        public bool Attack(string coordinates)
        {
            (int row, int col) = ParseCoordinates(coordinates);

            if (row < 0 || col < 0 || row >= Size || col >= Size)
                throw new ArgumentException("Coordinates are out of bounds.");

            if (Grid[row, col] == 'X' || Grid[row, col] == 'O')
                throw new InvalidOperationException("This position has already been attacked.");

            if (Grid[row, col] == 'S')
            {
                Grid[row, col] = 'X';
                foreach (var ship in Ships)
                {
                    ship.Hit(row, col);
                    if (ship.IsSunk())
                    {
                        Console.WriteLine($"Ship sunk: {ship.Name}!");
                        Ships.Remove(ship); // Optional: Remove the sunk ship from the list.
                        break;
                    }
                }
                return true;
            }
            else
            {
                Grid[row, col] = 'O';
                return false;
            }
        }



        public bool AllShipsSunk() => Ships.TrueForAll(ship => ship.IsSunk());

        public void DisplayForOwner()
        {
            Console.WriteLine("Your board:");
            Display(true);
        }

        public void DisplayForOpponent()
        {
            Console.WriteLine("Opponent's board:");
            Display(false);
        }

        private void Display(bool showShips)
        {
            Console.WriteLine("  A B C D E F G H I J");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"{i + 1,2} ");
                for (int j = 0; j < Size; j++)
                {
                    char cell = Grid[i, j];
                    if (cell == 'S' && !showShips) cell = '.';
                    Console.Write(cell + " ");
                }
                Console.WriteLine();
            }
        }

        private (int, int) ParseCoordinates(string coordinates)
        {
            if (coordinates.Length < 2 || coordinates.Length > 3)
                throw new ArgumentException("Invalid coordinates format.");

            char letter = coordinates[0];
            string number = coordinates.Substring(1);

            if (!char.IsLetter(letter) || !int.TryParse(number, out int row))
                throw new ArgumentException("Invalid coordinates format.");

            int col = char.ToUpper(letter) - 'A';
            return (row - 1, col);
        }
    }

}
