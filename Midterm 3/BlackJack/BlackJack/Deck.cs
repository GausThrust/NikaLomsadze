using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    class Deck
    {
        private List<Card> cards;
        private Random rand;

        public Deck()
        {
            rand = new Random();
            cards = new List<Card>();
            string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

            foreach (var rank in ranks)
            {
                for (int i = 0; i < 4; i++)
                {
                    cards.Add(new Card(rank));
                }
            }
        }

        public void Shuffle()
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }



        public Card DrawCard()
        {
            if (cards.Count == 0)
            {
                throw new Exception("No more cards in the deck.");
            }
            Card drawnCard = cards[0];
            cards.RemoveAt(0);
            return drawnCard;
        }

        public int CardsRemaining()
        {
            return cards.Count;
        }
    }
}