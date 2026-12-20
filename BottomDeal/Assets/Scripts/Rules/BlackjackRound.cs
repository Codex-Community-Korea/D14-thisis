using System;
using System.Collections.Generic;

namespace BottomDeal.Rules
{
    public enum Turn { Guest, Dealer, Finished }

    public sealed class BlackjackRound
    {
        private readonly Deck deck;
        private readonly List<Card> guest = new List<Card>();
        private readonly List<Card> dealer = new List<Card>();
        private readonly List<Card> hidden = new List<Card>();
        private Outcome? forcedResult;

        public IReadOnlyList<Card> Guest { get; }
        public IReadOnlyList<Card> Dealer { get; }
        public IReadOnlyList<Card> Hidden { get; }
        public int GuestTotal => Blackjack.Total(guest);
        public int DealerTotal => Blackjack.Total(dealer);
        public Turn CurrentTurn { get; private set; } = Turn.Guest;
        public Outcome? Result => forcedResult ?? (CurrentTurn == Turn.Finished
            ? Blackjack.Compare(GuestTotal, DealerTotal) : (Outcome?)null);

        public BlackjackRound(Deck deck)
        {
            this.deck = deck ?? throw new ArgumentNullException(nameof(deck));
            var opening = deck.DealOpening();
            guest.Add(opening.guest);
            dealer.Add(opening.dealer);
            Guest = guest.AsReadOnly();
            Dealer = dealer.AsReadOnly();
            Hidden = hidden.AsReadOnly();
        }

        public Card Hit(DrawSource source)
        {
            if (CurrentTurn == Turn.Finished) throw new InvalidOperationException("Round ended.");
            var card = deck.Draw(source);
            if (CurrentTurn == Turn.Guest)
            {
                guest.Add(card);
                EvaluateGuest();
            }
            else
            {
                dealer.Add(card);
                if (!Blackjack.MustHit(DealerTotal)) CurrentTurn = Turn.Finished;
            }
            return card;
        }

        internal void EndOnCatch()
        {
            forcedResult = Outcome.Caught;
            CurrentTurn = Turn.Finished;
        }

        private void EvaluateGuest()
        {
            int total = GuestTotal;
            CurrentTurn = Blackjack.IsBust(total) ? Turn.Finished :
                Blackjack.MustHit(total) ? Turn.Guest : Turn.Dealer;
        }

        internal ExchangePlan? Plan(Trick kind)
        {
            if (kind == Trick.Hide)
            {
                if (guest.Count < 2) return null;
                int last = guest.Count - 1;
                return new ExchangePlan(kind, last, guest[last]);
            }
            var trial = guest.ToArray();
            int before = GuestTotal;
            int first = kind == Trick.Sleeve ? guest.Count - 1 : 0;
            for (int index = guest.Count - 1; index >= first; index--)
            {
                for (int i = 1; i < deck.Count - 1; ++i)
                {
                    trial[index] = deck.Interior(i);
                    int after = Blackjack.Total(trial);
                    if (kind == Trick.Sleeve ? after > before && after <= before + 3 :
                        after >= 17 && after <= 21)
                        return new ExchangePlan(kind, index, trial[index]);
                }
                trial[index] = guest[index];
            }
            return null;
        }

        internal void Apply(ExchangePlan plan)
        {
            if (plan.Kind == Trick.Hide)
            {
                hidden.Add(guest[plan.Index]);
                guest.RemoveAt(plan.Index);
            }
            else
            {
                deck.Exchange(plan.Card, guest[plan.Index]);
                guest[plan.Index] = plan.Card;
            }
            EvaluateGuest();
        }

    }
}
