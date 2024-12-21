using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    class Knight : ChessPiece
    {
        public Knight(string color, (int X, int Y) position) : base("Knight", color, position) { }

        public override List<(int X, int Y)> GetValidMoves(ChessBoard board)
        {
            var moves = new List<(int X, int Y)>
            {
                (Position.X + 2, Position.Y + 1),
                (Position.X + 2, Position.Y - 1),
                (Position.X - 2, Position.Y + 1),
                (Position.X - 2, Position.Y - 1),
                (Position.X + 1, Position.Y + 2),
                (Position.X + 1, Position.Y - 2),
                (Position.X - 1, Position.Y + 2),
                (Position.X - 1, Position.Y - 2)
            };

            moves.RemoveAll(move => !board.IsWithinBounds(move) || board.IsAllyPiece(move, Color));
            return moves;
        }
    }
}
