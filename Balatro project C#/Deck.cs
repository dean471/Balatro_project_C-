using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Balatro_project_C_
{
   public class Deck
    {
        
        private List<Card> cards;
        private List<Card> drawnCards;

        public Deck()
        {
            cards = new List<Card>();
            drawnCards = new List<Card>();

            //maak een kaart voor elke combinatie van rank en suit//
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    Card card = new Card(rank, suit);
                    cards.Add(card);
               }
            }
            
        }
        //trek een kaart uit het deck en verwijder deze uit de lijst van beschikbare kaarten//
        public Card DrawCard() 
        { 
            if (cards.Count == 0)
            {
                throw new InvalidOperationException("No cards left in the deck.");
            }
            Card drawnCard = cards[0];
            cards.RemoveAt(0);
            drawnCards.Add(drawnCard);
            return drawnCard;
        }
        //geef het aantal beschikbare kaarten in het deck terug//
        public int AvailableCount => cards.Count;

        public int DrawnCount => drawnCards.Count;

        public void PrintDeck()
        {
            foreach (Card card in cards)
            {
                card.PrintCard();

            }
        }
    }
}
