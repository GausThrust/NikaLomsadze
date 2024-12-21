using System;

namespace Chess
{


    class Program
    {
        static void Main(string[] args)
        {
            var board = new ChessBoard();
            var pieces = new List<ChessPiece>();

            void AddPieceManually(Func<(int X, int Y), ChessPiece> pieceFactory, string color)
            {
                while (true)
                {
                    try
                    {
                        Console.Clear();
                        board.PrintBoard();

                        Console.WriteLine($"Enter the position to place the {color} {pieceFactory.Method.ReturnType.Name} (e.g., A2):");
                        string input = Console.ReadLine()?.ToUpper();
                        if (string.IsNullOrWhiteSpace(input) || input.Length != 2 || input[0] < 'A' || input[0] > 'H' || !int.TryParse(input[1].ToString(), out int row) || row < 1 || row > 8)
                            throw new InvalidMoveException("Invalid input. Please enter a valid position like A2.");

                        int x = input[0] - 'A';
                        int y = row - 1;
                        var position = (x, y);

                        if (!board.IsPositionEmpty(position))
                            throw new InvalidMoveException("Position is already occupied. Choose another position.");

                        var piece = pieceFactory(position);
                        board.PlacePiece(piece);
                        pieces.Add(piece);

                        if (piece is King && board.IsKingInCheck(color))
                        {
                            board.MovePiece(piece, (-1, -1));
                            pieces.Remove(piece);
                            throw new InvalidMoveException("King cannot be placed in check. Choose another position.");
                        }

                        break;
                    }
                    catch (InvalidMoveException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }

            Console.WriteLine("Placing White pieces.");
            AddPieceManually(pos => new King("White", pos), "White");

            Console.WriteLine("How many Pawns do you want to add? (Maximum 8):");
            int pawnCount = 0;
            while (true)
            {
                try
                {
                    string input = Console.ReadLine();
                    if (!int.TryParse(input, out pawnCount) || pawnCount < 0 || pawnCount > 8)
                        throw new InvalidMoveException("Invalid input. Enter a number between 0 and 8.");
                    break;
                }
                catch (InvalidMoveException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            for (int i = 0; i < pawnCount; i++)
            {
                AddPieceManually(pos => new Pawn("White", pos), "White");
            }
            AddPieceManually(pos => new Knight("White", pos), "White");
            AddPieceManually(pos => new Bishop("White", pos), "White");

            Console.WriteLine("Placing Black pieces.");
            AddPieceManually(pos => new King("Black", pos), "Black");

            Console.WriteLine("How many Pawns do you want to add? (Maximum 8):");
            while (true)
            {
                try
                {
                    string input = Console.ReadLine();
                    if (!int.TryParse(input, out pawnCount) || pawnCount < 0 || pawnCount > 8)
                        throw new InvalidMoveException("Invalid input. Enter a number between 0 and 8.");
                    break;
                }
                catch (InvalidMoveException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            for (int i = 0; i < pawnCount; i++)
            {
                AddPieceManually(pos => new Pawn("Black", pos), "Black");
            }
            AddPieceManually(pos => new Knight("Black", pos), "Black");
            AddPieceManually(pos => new Bishop("Black", pos), "Black");

            string currentPlayer = "White";
            while (true)
            {
                try
                {
                    Console.Clear();
                    board.PrintBoard();
                    Console.WriteLine($"{currentPlayer}'s turn.");

                    Console.WriteLine("Enter the position of the piece to move (e.g., A2):");
                    string fromInput = Console.ReadLine()?.ToUpper();
                    if (string.IsNullOrWhiteSpace(fromInput) || fromInput.Length != 2 || fromInput[0] < 'A' || fromInput[0] > 'H' || !int.TryParse(fromInput[1].ToString(), out int fromRow) || fromRow < 1 || fromRow > 8)
                        throw new InvalidMoveException("Invalid input. Please enter a valid position like A2.");

                    int fromX = fromInput[0] - 'A';
                    int fromY = fromRow - 1;
                    var fromPosition = (fromX, fromY);

                    var piece = board.GetPieceAtPosition(fromPosition);
                    if (piece == null || piece.Color != currentPlayer)
                        throw new InvalidMoveException("No valid piece selected. Try again.");

                    var validMoves = piece.GetValidMoves(board);
                    if (validMoves.Count == 0)
                        throw new InvalidMoveException("No valid moves for this piece. Try another.");

                    Console.WriteLine("Valid moves:");
                    foreach (var move in validMoves)
                    {
                        char col = (char)(move.X + 'A');
                        int row = move.Y + 1;
                        Console.WriteLine($"{col}{row}");
                    }

                    Console.WriteLine("Enter the position to move to (e.g., B3):");
                    string toInput = Console.ReadLine()?.ToUpper();
                    if (string.IsNullOrWhiteSpace(toInput) || toInput.Length != 2 || toInput[0] < 'A' || toInput[0] > 'H' || !int.TryParse(toInput[1].ToString(), out int toRow) || toRow < 1 || toRow > 8)
                        throw new InvalidMoveException("Invalid input. Please enter a valid position like B3.");

                    int toX = toInput[0] - 'A';
                    int toY = toRow - 1;
                    var toPosition = (toX, toY);

                    if (!validMoves.Contains(toPosition))
                        throw new InvalidMoveException("This move is not valid. Try again.");

                    board.MovePiece(piece, toPosition);

                    currentPlayer = currentPlayer == "White" ? "Black" : "White";
                }
                catch (InvalidMoveException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                }
            }
        }
    }
}





