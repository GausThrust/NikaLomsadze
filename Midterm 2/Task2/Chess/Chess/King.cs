using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    class King : ChessPiece
    {
        
        public King(string color, (int X, int Y) position) : base("King", color, position) { }

        public override List<(int X, int Y)> GetValidMoves(ChessBoard board)
        {
            var moves = new List<(int X, int Y)>
            {
                (Position.X + 1, Position.Y), (Position.X - 1, Position.Y),
                (Position.X, Position.Y + 1), (Position.X, Position.Y - 1),
                (Position.X + 1, Position.Y + 1), (Position.X - 1, Position.Y - 1),
                (Position.X + 1, Position.Y - 1), (Position.X - 1, Position.Y + 1)
            };

            moves.RemoveAll(move => !board.IsWithinBounds(move) || board.IsAllyPiece(move, Color));
            return moves;
        }
    }
}
