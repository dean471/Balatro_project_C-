using System;
using System.Collections.Generic;
using System.Text;

namespace Balatro_project_C_
{
    public class Hand
    {
       List<Card> cards;
       List<Card> SelectedCards;
        public Hand()
        {
            this.cards = new List<Card>();
            this.SelectedCards = new List<Card>();
        }
        //voeg een kaart toe aan de hand//
        public void AddCard(Card card)
        {
            this.cards.Add(card);
        }

        public int PrintHand()
        {
            foreach (Card card in this.cards)
            {
                card.PrintCard();
            }
            return this.cards.Count;
        }
        //geef het aantal kaarten in de hand terug//
        public int GetCardCount() => this.cards.Count;
              public void SelectCard(Card card)
             {
                    if (this.cards.Contains(card))
                  {
                    if (!this.SelectedCards.Contains(card))
                  {
                    this.SelectedCards.Add(card);
                   }
             } 
                 }
        //verwijder een kaart uit de lijst van geselecteerde kaarten//
        public void DeselectCard(Card card)
        {
            this.SelectedCards.Remove(card);
        }
        public List<Card> RemoveSelectedCards()
        {
            List<Card> removedCards = new List<Card>(this.SelectedCards);

            foreach (Card card in removedCards)
            {
                this.cards.Remove(card);
            }

            this.SelectedCards.Clear();

            return removedCards;
        }
    }
}
