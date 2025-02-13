using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    class Card
    {
        public string Rank { get; }

        public Card(string rank)
        {
            Rank = rank;
        }

        public int GetValue()
        {
            if (int.TryParse(Rank, out int value)) return value;
            return Rank == "A" ? 11 : 10;
        }
    }

}
