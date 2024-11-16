namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please choose the size of Board: ");
            int size = Convert.ToInt32(Console.ReadLine());
            
            string[,] GameBoard = new string[size, size];
            bool GameWon = false;
            int moves = 0;
            string currentPlayer = "X";
            int x = 1;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    string tile = x.ToString();
                    GameBoard[i, j] = tile;
                    x++;
                }
            }

            

            while (moves < (int)Math.Pow(size, 2) && !GameWon)
            {

                
                for (int i = 0; i < size; i++)
                {
                    for (int j = 0; j < size; j++)
                    {
                        Console.Write(GameBoard[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine($"Player {currentPlayer}, enter your move with coordinates: " );
                int input1 = Convert.ToInt32(Console.ReadLine());
                int input2 = Convert.ToInt32(Console.ReadLine());


                bool validMove = false;

                for (int i = 0; i < size; i++)
                {
                    for (int j = 0; j < size; j++)
                    {
                        if (GameBoard[i, j] == GameBoard[input1, input2])
                        {
                            GameBoard[i, j] = currentPlayer;
                            validMove = true;
                            moves++;
                            break;
                        }
                    }
                    if (validMove) break;
                }

                if (!validMove)
                {
                    Console.WriteLine("Invalid move. Try again.");
                    continue;
                }

                GameWon =
                     (GameBoard[0, 0] == currentPlayer && GameBoard[0, 1] == currentPlayer && GameBoard[0, 2] == currentPlayer) ||
                     (GameBoard[1, 0] == currentPlayer && GameBoard[1, 1] == currentPlayer && GameBoard[1, 2] == currentPlayer) ||
                     (GameBoard[2, 0] == currentPlayer && GameBoard[2, 1] == currentPlayer && GameBoard[2, 2] == currentPlayer) ||
                     (GameBoard[0, 0] == currentPlayer && GameBoard[1, 0] == currentPlayer && GameBoard[2, 0] == currentPlayer) ||
                     (GameBoard[0, 1] == currentPlayer && GameBoard[1, 1] == currentPlayer && GameBoard[2, 1] == currentPlayer) ||
                     (GameBoard[0, 2] == currentPlayer && GameBoard[1, 2] == currentPlayer && GameBoard[2, 2] == currentPlayer) ||
                     (GameBoard[0, 0] == currentPlayer && GameBoard[1, 1] == currentPlayer && GameBoard[2, 2] == currentPlayer) ||
                     (GameBoard[0, 2] == currentPlayer && GameBoard[1, 1] == currentPlayer && GameBoard[2, 0] == currentPlayer);



                if (!GameWon) currentPlayer = currentPlayer == "X" ? "O" : "X";
             
            }
            if (GameWon)
                Console.WriteLine($"Player {currentPlayer} wins!");
            else
                Console.WriteLine("It's a draw!");
        }          
    }
}
