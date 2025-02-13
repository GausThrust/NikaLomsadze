using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    class Player
    {
        public string Name { get; }
        public int Balance { get; private set; }
        private List<Card> currentHand;
        private int bet;

        public Player(string name, int balance)
        {
            Name = name;
            Balance = balance;
            currentHand = new List<Card>();
        }

        public void ResetHand()
        {
            currentHand.Clear();
        }

        public bool PlaceBet(int amount)
        {
            if (amount > Balance)
            {
                return false;
            }
            bet = amount;
            Balance -= amount;
            return true;
        }

        public void WinBet()
        {
            Balance += bet * 2;
        }

        public void PushBet()
        {
            Balance += bet;
        }

        public void AddCard(Card card)
        {
            currentHand.Add(card);
        }


        public int GetHandValue()
        {
            int total = 0;
            int aceCount = 0;
            foreach (var card in currentHand)
            {
                total += card.GetValue();
                if (card.Rank == "A")
                    aceCount++;
            }
            while (total > 21 && aceCount > 0)
            {
                total -= 10;
                aceCount--;
            }
            return total;
        }

        public string DisplayHand()
        {
            return string.Join(", ", currentHand.ConvertAll(card => card.Rank));
        }
    }

}
