using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    class Bishop : ChessPiece
    {
        public Bishop(string color, (int X, int Y) position) : base("Bishop", color, position) { }

        public override List<(int X, int Y)> GetValidMoves(ChessBoard board)
        {
            var moves = new List<(int X, int Y)>();

         
            AddDiagonalMoves(board, moves, (1, 1));  
            AddDiagonalMoves(board, moves, (-1, 1)); 
            AddDiagonalMoves(board, moves, (1, -1)); 
            AddDiagonalMoves(board, moves, (-1, -1)); 

            return moves;
        }

        private void AddDiagonalMoves(ChessBoard board, List<(int X, int Y)> moves, (int dX, int dY) direction)
        {
            var position = Position;

            while (true)
            {
                position = (position.X + direction.dX, position.Y + direction.dY);

                if (!board.IsWithinBounds(position) || board.IsAllyPiece(position, Color))
                    break;

                moves.Add(position);

                if (board.IsEnemyPiece(position, Color))
                    break;
            }
        }
    }
}
