using BottomDeal.Rules;
using UnityEngine;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private BlackjackRound observedHand;
        private int hiddenCount;
        private bool closingGap;
        private Vector2[] earlierSlots = new Vector2[0], currentSlots = new Vector2[0];

        // Refresh calls this just before Row.Show reflows the surviving cards.
        private void RememberSlots()
        {
            var hand = Game.Round;
            if (hand != observedHand || Game.Slow <= 0f) closingGap = false;
            else if (hand.Hidden.Count > hiddenCount)
            {
                int count = hand.Guest.Count;
                if (earlierSlots.Length < count)
                {
                    earlierSlots = new Vector2[count];
                    currentSlots = new Vector2[count];
                }
                // Hide always takes the last card. Its view is already absent on the table.
                for (int i = 0; i < count; ++i)
                    earlierSlots[i] = guestRow.At(i).Root.anchoredPosition;
                closingGap = true;
            }
            observedHand = hand;
            hiddenCount = hand.Hidden.Count;
        }

        // Call just after Row.Show, including on Q/E refreshes. Do not recapture earlierSlots.
        private void RememberDestinations()
        {
            if (!closingGap) return;
            for (int i = 0; i < Game.Round.Guest.Count; ++i)
                currentSlots[i] = guestRow.At(i).Root.anchoredPosition;
        }

        // Replaces the old 5-degree drift. The rule already updated the hand and sum.
        private void SampleChangedCard()
        {
            if (Game.Slow <= 0f || Game.Over || Game.Round.Result.HasValue) return;
            float u = Mathf.Clamp01(1f - Game.Slow / guest.pressure.slowSeconds);
            if (closingGap)
            {
                float p = DealEase(u / .62f);
                for (int i = 0; i < Game.Round.Guest.Count; ++i)
                    guestRow.At(i).Root.anchoredPosition = Vector2.Lerp(earlierSlots[i], currentSlots[i], p);
                return;
            }
            var card = guestRow.At(Game.ChangedCard).Root;
            float lift = DealEase(u / .13f) * (1f - DealEase((u - .13f) / .87f));
            float turn = DealEase(u / .20f) * (1f - DealEase((u - .20f) / .62f));
            card.localRotation = Quaternion.Euler(0f, 0f, 4f * turn);
            card.anchoredPosition = new Vector2(card.anchoredPosition.x, -64f + 3f * lift);
        }
    }
}
