using System;
using System.Collections.Generic;
using System.Text;

namespace Balatro_project_C_
{
    //maakt een kaart met een rank en suit//
    public class Card
   {
        Rank rank;
        Suit  suit;

        public Card(Rank rank, Suit suit)
        {
            this.rank = rank;
            this.suit = suit;
        }
        public void PrintCard()
        {
            Console.WriteLine(this.rank.ToString() + " of " + this.suit.ToString());
        }
        public Rank GetRank()
        {
            return this.rank;
        }
        public Suit GetSuit()
        {
            return this.suit;
        }
    } 
}
