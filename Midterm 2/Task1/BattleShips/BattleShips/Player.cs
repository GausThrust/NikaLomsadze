using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    public class Player
    {
        public string Name { get; private set; }
        public Board Board { get; private set; }

        public Player(string name)
        {
            Name = name;
            Board = new Board();
        }

        public void SetupBoard()
        {
            Console.WriteLine($"{Name}, place your ships on the board.");
            foreach (var shipInfo in new (string Name, int Size)[]
            {
                ("Aircraft Carrier", 5),
                ("Battleship", 4),
                ("Cruiser", 3),
                ("Submarine", 3),
                ("Destroyer", 2)
            })
            {
                bool placed = false;
                while (!placed)
                {
                    Console.WriteLine($"Place {shipInfo.Name} ({shipInfo.Size} spaces long).");
                    Console.Write("Enter starting coordinate (e.g., A1): ");
                    string start = Console.ReadLine();
                    Console.Write("Enter direction (H for horizontal, V for vertical): ");
                    char direction = char.ToUpper(Console.ReadKey().KeyChar);
                    Console.WriteLine();

                    try
                    {
                        Board.PlaceShip(new Ship(shipInfo.Size, shipInfo.Name), start, direction);
                        placed = true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                Console.Clear();
                Board.DisplayForOwner();
            }
        }

        
    }
}
