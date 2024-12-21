using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    abstract class ChessPiece
    {
        public string Name { get; private set; }
        public string Color { get; private set; }
        public (int X, int Y) Position { get; protected set; }

        protected ChessPiece(string name, string color, (int X, int Y) position)
        {
            Name = name;
            Color = color;
            Position = position;
        }

        public abstract List<(int X, int Y)> GetValidMoves(ChessBoard board);

        public virtual bool Move((int X, int Y) newPosition, ChessBoard board)
        {
            if (!board.IsWithinBounds(newPosition))
                throw new InvalidOperationException("Move is out of board bounds.");

            Position = newPosition;
            return true;
        }
    }
}

