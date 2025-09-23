using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Deck
{
    List<Card> cards = new List<Card>();

    //Deck Constructor
    public Deck()
    {
        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                //create a new card and add it to the deck
                Card newcard = new Card(suit, rank);
                cards.Add(newcard);
            }
        }
    }

    //Implement a property to get Cards
    public IReadOnlyList<Card> Cards
    {
        get { return cards.AsReadOnly(); }
    }


    //Takes top card from deck (if deck is not empty, otherwise return null)
    public Card TakeTopCard()
    {
        //implementation
        if (cards.Count == 0)
            throw new InvalidOperationException("The deck is empty!");

        Card topCard = cards[0];
        cards.RemoveAt(0);
        return topCard;
    }

    //Shuffle Method
    public void Shuffle()
    {
        //implementation
        Random rng = new Random();
        int n = cards.Count;

        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Card temp = cards[k];
            cards[k] = cards[n];
            cards[n] = temp;
        }
    }

    //Cut method
    public void Cut(int index)
    {
        //implementation
        if (index <= 0 || index >= cards.Count)
            return; // invalid cut, do nothing

        List<Card> top = cards.GetRange(0, index);
        List<Card> bottom = cards.GetRange(index, cards.Count - index);

        cards.Clear();
        cards.AddRange(bottom);
        cards.AddRange(top);
    }

    public bool Empty
    {
        get { return cards.Count == 0; }
    }
}

