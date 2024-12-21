using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    class ChessBoard
    {
        private readonly ChessPiece[,] _board = new ChessPiece[8, 8];

        public bool IsWithinBounds((int X, int Y) position)
        {
            return position.X >= 0 && position.X < 8 && position.Y >= 0 && position.Y < 8;
        }

        public bool IsPositionEmpty((int X, int Y) position)
        {
            return IsWithinBounds(position) && _board[position.X, position.Y] == null;
        }

        public bool IsEnemyPiece((int X, int Y) position, string color)
        {
            return IsWithinBounds(position) && _board[position.X, position.Y]?.Color != color && _board[position.X, position.Y] != null;
        }

        public bool IsAllyPiece((int X, int Y) position, string color)
        {
            return IsWithinBounds(position) && _board[position.X, position.Y]?.Color == color;
        }

        public void PlacePiece(ChessPiece piece)
        {
            _board[piece.Position.X, piece.Position.Y] = piece;
        }

        public void MovePiece(ChessPiece piece, (int X, int Y) newPosition)
        {
            _board[piece.Position.X, piece.Position.Y] = null;
            piece.Move(newPosition, this);
            _board[newPosition.X, newPosition.Y] = piece;
        }

        public void PrintBoard()
        {
            Console.WriteLine("   A  B  C  D  E  F  G  H");
            Console.WriteLine("  +--+--+--+--+--+--+--+--+");
            for (int y = 7; y >= 0; y--)
            {
                Console.Write($"{y + 1} |");
                for (int x = 0; x < 8; x++)
                {
                    var piece = _board[x, y];
                    if (piece != null)
                        Console.Write($"{piece.Name[0]}{piece.Color[0]}|");
                    else
                        Console.Write("  |");
                }
                Console.WriteLine($" {y + 1}");
                Console.WriteLine("  +--+--+--+--+--+--+--+--+");
            }
            Console.WriteLine("   A  B  C  D  E  F  G  H");
        }

        public ChessPiece GetPieceAtPosition((int X, int Y) position)
        {
            return IsWithinBounds(position) ? _board[position.X, position.Y] : null;
        }

        public bool IsKingInCheck(string color)
        {
            var king = _board.Cast<ChessPiece>().FirstOrDefault(p => p is King && p.Color == color);
            if (king == null) return false;

            var enemyPieces = _board.Cast<ChessPiece>().Where(p => p != null && p.Color != color);
            return enemyPieces.Any(piece => piece.GetValidMoves(this).Contains(king.Position));
        }
    }


}
