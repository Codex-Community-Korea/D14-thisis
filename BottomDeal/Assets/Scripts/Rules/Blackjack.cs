using System;
using System.Collections.Generic;

namespace BottomDeal.Rules
{
    public enum Outcome { DealerWin, DealerLoss, Push, Caught }

    public static class Blackjack
    {
        public static int Total(IReadOnlyList<Card> hand)
        {
            int sum = 0;
            bool hasAce = false;
            for (int i = 0; i < hand.Count; i++)
            {
                int rank = hand[i].Rank;
                hasAce |= rank == 1;
                sum += Math.Min(rank, 10);
            }
            return hasAce && sum <= 11 ? sum + 10 : sum;
        }

        public static bool IsBust(int total) => total > 21;
        public static bool MustHit(int total) => total < 17;

        public static Outcome Compare(int guest, int dealer)
        {
            if (IsBust(guest)) return Outcome.DealerWin;
            if (IsBust(dealer)) return Outcome.DealerLoss;
            if (dealer == guest) return Outcome.Push;
            return dealer > guest ? Outcome.DealerWin : Outcome.DealerLoss;
        }

        public static int Settle(int score, int roundPoints, Outcome outcome)
        {
            if (score < 0) throw new ArgumentOutOfRangeException(nameof(score));
            if (roundPoints < 0) throw new ArgumentOutOfRangeException(nameof(roundPoints));
            return outcome switch
            {
                Outcome.DealerWin => score + roundPoints,
                Outcome.DealerLoss => Math.Max(0, score - roundPoints / 2),
                Outcome.Push => score,
                Outcome.Caught => (int)(score + roundPoints * 5L / 2),
                _ => throw new ArgumentOutOfRangeException(nameof(outcome))
            };
        }
    }
}
