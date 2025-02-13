using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    class Game
    {
        private List<Player> players;
        private Deck deck;
        private const int MaxPlayers = 7;

        public Game()
        {
            players = new List<Player>();
            deck = new Deck();
            deck.Shuffle();
        }

        public void Start()
        {
            Console.WriteLine("Welcome to Blackjack!");
            Console.Write("Enter number of players (1-7): ");
            int numPlayers = int.Parse(Console.ReadLine());

            if (numPlayers < 1 || numPlayers > MaxPlayers)
            {
                throw new Exception("Invalid number of players.");
            }

            for (int i = 0; i < numPlayers; i++)
            {
                Console.Write($"Enter name for player {i + 1}: ");
                string name = Console.ReadLine();
                Console.Write($"Enter starting balance for {name}: ");
                int balance = int.Parse(Console.ReadLine());
                players.Add(new Player(name, balance));
            }

            while (players.Count > 0)
            {
                Dealer dealer = new Dealer();
                if (deck.CardsRemaining() < players.Count * 2 + 2)
                {
                    deck = new Deck();
                    deck.Shuffle();
                }

                foreach (var player in players)
                {
                    player.ResetHand();
                    Console.Write($"{player.Name}, enter your bet: ");
                    int bet = int.Parse(Console.ReadLine());
                    if (!player.PlaceBet(bet))
                    {
                        Console.WriteLine("Insufficient funds. Exiting game.");
                        players.Remove(player);
                        break;
                    }
                    player.AddCard(deck.DrawCard());
                    player.AddCard(deck.DrawCard());
                }

                dealer.ResetHand();
                dealer.AddCard(deck.DrawCard());
                dealer.AddCard(deck.DrawCard());

                foreach (var player in players)
                {
                    PlayerTurn(player);
                }

                DealerTurn(dealer);
                DetermineWinners(dealer);
                players.RemoveAll(p => p.Balance <= 0);

                Console.Write("Would any player like to leave? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    Console.Write("Enter player name to leave: ");
                    string name = Console.ReadLine();
                    players.RemoveAll(p => p.Name == name);
                    Console.WriteLine($"{name} has left the game.");
                }
            }
            Console.WriteLine("Game over! All players are out of money.");
        }

        private void PlayerTurn(Player player)
        {
            while (true)
            {
                Console.WriteLine($"{player.Name}'s balance: {player.Balance}");
                Console.WriteLine($"{player.Name}'s hand: {player.GetHandValue()} ({player.DisplayHand()})");
                Console.Write("Hit or Stand? (h/s): ");
                string choice = Console.ReadLine().ToLower();

                if (choice == "h")
                {
                    player.AddCard(deck.DrawCard());
                    if (player.GetHandValue() > 21)
                    {
                        Console.WriteLine($"{player.Name} busted!");
                        break;
                    }
                }
                else
                {
                    break;
                }
            }
        }



        private void DealerTurn(Dealer dealer)
        {
            Console.WriteLine($"Dealer's hand: {dealer.GetHandValue()} ({dealer.DisplayHand()})");
            while (dealer.GetHandValue() < 17)
            {
                dealer.AddCard(deck.DrawCard());
                Console.WriteLine($"Dealer draws: {dealer.GetHandValue()} ({dealer.DisplayHand()})");
            }
            if (dealer.GetHandValue() > 21)
            {
                Console.WriteLine("Dealer busted!");
            }
        }

        private void DetermineWinners(Dealer dealer)
        {
            int dealerValue = dealer.GetHandValue();
            foreach (var player in players)
            {
                int playerValue = player.GetHandValue();
                if (playerValue > 21)
                {
                    Console.WriteLine($"{player.Name} loses!");
                }
                else if (dealerValue > 21 || playerValue > dealerValue)
                {
                    Console.WriteLine($"{player.Name} wins!");
                    player.WinBet();
                }
                else if (playerValue == dealerValue)
                {
                    Console.WriteLine($"{player.Name} pushes!");
                    player.PushBet();
                }
                else
                {
                    Console.WriteLine($"{player.Name} loses!");
                }
            }
        }
    }

}