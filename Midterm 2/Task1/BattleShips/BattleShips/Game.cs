using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    public class Game
    {
        private Player Player1;
        private Player Player2;
        private Player CurrentPlayer;
        private Player Opponent;

        public void Start()
        {
            Console.WriteLine("Welcome to Battleships!");
            Player1 = new Player("Player 1");
            Player2 = new Player("Player 2");

            Console.WriteLine("Player 1, set up your board.");
            Player1.SetupBoard();
            Console.Clear();

            Console.WriteLine("Player 2, set up your board.");
            Player2.SetupBoard();
            Console.Clear();

            CurrentPlayer = Player1;
            Opponent = Player2;

            PlayGame();
        }


        private void PlayGame()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"{CurrentPlayer.Name}'s turn.");
                Console.WriteLine("Opponent's board:");
                Opponent.Board.DisplayForOpponent();

                Console.Write("Enter coordinates to attack (e.g., A5): ");
                string coordinates = Console.ReadLine();

                try
                {
                    bool hit = Opponent.Board.Attack(coordinates);
                    if (hit)
                    {
                        Console.WriteLine("Hit!");
                        if (Opponent.Board.AllShipsSunk())
                        {
                            Console.WriteLine($"{CurrentPlayer.Name} wins!");
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Miss.");
                        SwapTurns();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }


        private void SwapTurns()
        {
            Player temp = CurrentPlayer;
            CurrentPlayer = Opponent;
            Opponent = temp;
        }
    }
}
