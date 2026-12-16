using System;
using System.Collections.Generic;
using System.Text;

namespace Balatro_project_C_
{
   public class Evaluator
    {
        public int GetCardPoints(Card card)
        {
            switch (card.GetRank()) //geef het aantal punten terug op basis van de rank van de kaart//
            {
                case Rank.TWO:
                    return 2;

                case Rank.THREE:
                    return 3;

                case Rank.FOUR:
                    return 4;

                case Rank.FIVE:
                    return 5;

                case Rank.SIX:
                    return 6;

                case Rank.SEVEN:
                    return 7;

                case Rank.EIGHT:
                    return 8;

                case Rank.NINE:
                    return 9;

                case Rank.TEN:
                case Rank.JACK:
                case Rank.QUEEN:
                case Rank.KING:
                    return 10;

                case Rank.ACE:
                    return 11;

                default:
                    throw new ArgumentException("Invalid card rank");
            }
        }

    }
}
