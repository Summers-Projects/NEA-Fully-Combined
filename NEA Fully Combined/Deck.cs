using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA_Fully_Combined
{
    internal class Deck
    {
        private List<Card> deck = new List<Card>();
        private Random rng = new Random();
        public void MakeDeck(int numOfDecks)
        {
            string suit = "";
            for (int x = 0; x < numOfDecks; x++)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 1; j < 14; j++)
                    {
                        if (i == 0) { suit = "S"; }
                        else if (i == 1) { suit = "C"; }
                        else if (i == 2) { suit = "D"; }
                        else if (i == 3) { suit = "H"; }
                        Card card = new Card();
                        card.SetCard(suit, j);
                        deck.Add(card);
                    }
                }
            }
        }
        public void ShuffleDeck()
        { // Shuffles the deck using LinQ
            deck = deck.OrderBy(_ => rng.Next()).ToList();
        }
        public void RemoveCard(int i)
        {
            deck.RemoveAt(i);
        }
        public void AddCard(int i, Card card)
        {
            deck.Insert(i, card);
        }
        public void SetPosition(int i)
        {
            deck[i - 1].SetPosition(i);
        }
        public string GetCardNum(int i)
        {
            return deck[i].GetNum();
        }
        public string GetCardSuit(int i)
        {
            return deck[i].GetSuit();
        }
        public int GetPosition(int i)
        {
            return deck[i].GetPosition();
        }
        public Card GetCard(int i)
        {
            return deck[i];
        }
        public int Count()
        {
            return deck.Count;
        }
        public void SetDeck(List<Card> cards)
        {
            deck = cards;
        }
        public List<Card> GetCards()
        {
            return deck;
        }
    }
}
