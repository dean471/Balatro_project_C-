using Balatro_project_C_;
namespace UnitTest
{
    public class UnitTest1
    { 
      
        [Fact]
        public void TestDrawCard()
        {
            Deck myDeck = new Deck();

            Card drawnCard = myDeck.DrawCard();
            
            Assert.Equal(1, myDeck.DrawnCount);
            Assert.Equal(51, myDeck.AvailableCount);
        }
        [Fact]
        public void TestEmptyDeck()
        {
            Deck myDeck = new Deck();

            for (int i = 0; i < 52; i++)
            {
                myDeck.DrawCard();
            }

            Assert.Throws<InvalidOperationException>(() => myDeck.DrawCard());
        }

        [Fact]
        public void TestAddCard()
        {
            Hand myHand = new Hand();
            Deck myDeck = new Deck();

            Card card = myDeck.DrawCard();
            myHand.AddCard(card);

            Assert.Equal(1, myHand.GetCardCount());
        }
        [Fact]
        public void TestSelectCard()
        {
            Hand myHand = new Hand();
            Deck myDeck = new Deck();

            Card card = myDeck.DrawCard();
            myHand.AddCard(card);

            myHand.SelectCard(card);

            List<Card> removedCards = myHand.RemoveSelectedCards();

            Assert.Single(removedCards);
            Assert.Equal(0, myHand.GetCardCount());
        }
        [Fact]
        public void TestDeselectCard()
        {
            Hand myHand = new Hand();
            Deck myDeck = new Deck();

            Card card = myDeck.DrawCard();
            myHand.AddCard(card);

            myHand.SelectCard(card);
            myHand.DeselectCard(card);

            List<Card> removedCards = myHand.RemoveSelectedCards();

            Assert.Empty(removedCards);
            Assert.Equal(1, myHand.GetCardCount());
        }
    }
}
