using System;
using System.Collections.Generic;

namespace BottomDeal.Rules
{
    public enum Suit { Clubs, Diamonds, Hearts, Spades }
    public enum DrawSource { Top, Bottom }

    public readonly struct Card
    {
        public Suit Suit { get; }
        public int Rank { get; } // Ace = 1, Jack = 11, Queen = 12, King = 13

        public Card(Suit suit, int rank)
        {
            if ((uint)suit > (uint)Suit.Spades) throw new ArgumentOutOfRangeException(nameof(suit));
            if (rank < 1 || rank > 13) throw new ArgumentOutOfRangeException(nameof(rank));
            Suit = suit;
            Rank = rank;
        }
    }

    public sealed class Deck
    {
        public const int ReshuffleBelow = 18;
        public const int MinOpeningRank = 4;
        public const int MaxOpeningRank = 10;

        private readonly Random random;
        private readonly List<Card> cards = new List<Card>(52);

        public int Count => cards.Count;
        public Card? Top => Count == 0 ? (Card?)null : cards[0];
        public Card? Bottom => Count == 0 ? (Card?)null : cards[Count - 1];

        public Deck(int seed)
        {
            random = new Random(seed);
            Shuffle();
        }

        private void Shuffle()
        {
            cards.Clear();
            for (int suit = 0; suit < 4; suit++)
            for (int rank = 1; rank <= 13; rank++)
            {
                var card = new Card((Suit)suit, rank);
                cards.Add(card);
            }

            for (int i = Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }

        private static bool IsOpeningCard(Card card) =>
            card.Rank >= MinOpeningRank && card.Rank <= MaxOpeningRank;

        public (Card guest, Card dealer) DealOpening()
        {
            // A depleted deck may have plenty of cards but fewer than two legal openers.
            int first = cards.FindIndex(IsOpeningCard);
            if (Count < ReshuffleBelow || first < 0 || cards.FindIndex(first + 1, IsOpeningCard) < 0)
                Shuffle();

            var guest = TakeAt(cards.FindIndex(IsOpeningCard));
            return (guest, TakeAt(cards.FindIndex(IsOpeningCard)));
        }

        internal Card Interior(int index)
        {
            if (index <= 0 || index >= Count - 1) throw new ArgumentOutOfRangeException(nameof(index));
            return cards[index];
        }

        internal void Exchange(Card incoming, Card outgoing)
        {
            int index = cards.IndexOf(incoming);
            if (index <= 0 || index >= Count - 1) throw new InvalidOperationException("Invalid exchange.");
            cards[index] = outgoing;
        }

        private Card TakeAt(int index)
        {
            var card = cards[index];
            cards.RemoveAt(index);
            return card;
        }

        public Card Draw(DrawSource source)
        {
            if (Count == 0) throw new InvalidOperationException("The deck is empty.");
            return source switch
            {
                DrawSource.Top => TakeAt(0),
                DrawSource.Bottom => TakeAt(Count - 1),
                _ => throw new ArgumentOutOfRangeException(nameof(source))
            };
        }
    }
}
