using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    class Pawn : ChessPiece
    {
        public Pawn(string color, (int X, int Y) position) : base("Pawn", color, position) { }

        public override List<(int X, int Y)> GetValidMoves(ChessBoard board)
        {
            var moves = new List<(int X, int Y)>();
            int direction = Color == "White" ? 1 : -1;

            
            var forward = (Position.X, Position.Y + direction);
            if (board.IsPositionEmpty(forward))
                moves.Add(forward);

            if ((Color == "White" && Position.Y == 1) || (Color == "Black" && Position.Y == 6))
            {
                var doubleForward = (Position.X, Position.Y + 2 * direction);
                if (board.IsPositionEmpty(doubleForward) && board.IsPositionEmpty(forward))
                    moves.Add(doubleForward);
            }

            // Captures
            var captureLeft = (Position.X - 1, Position.Y + direction);
            var captureRight = (Position.X + 1, Position.Y + direction);

            if (board.IsEnemyPiece(captureLeft, Color)) moves.Add(captureLeft);
            if (board.IsEnemyPiece(captureRight, Color)) moves.Add(captureRight);

            return moves;
        }
    }
}
