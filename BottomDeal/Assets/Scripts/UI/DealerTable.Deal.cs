using UnityEngine;

namespace BottomDeal.UI
{
    // Uses the existing DealerTable fields moving, destination, finishTime and DealSeconds.
    public sealed partial class DealerTable
    {
        private RectTransform topPile, bottomPile, dealPile, returnRow;
        private Vector2 pileHome, cardHome;
        private int returnIndex;
        private bool dealingToGuest, switchingTurn;
        private string priorDealPrompt, nextDealPrompt;

        // Presentation only. Input, time, totals and the result are owned by Stage.
        private void SampleLanding(float ms)
        {
            float slide = DealEase(ms / 88f);
            bool placed = ms >= PlaceMs - .0001f;
            float turnMix = DealEase((ms - 64f) / 80f);
            guestRow.SampleLanding(dealingToGuest, slide, placed, turnMix);
            dealerRow.SampleLanding(!dealingToGuest, slide, placed, turnMix);
            if (!switchingTurn) return;
            message.text = placed ? nextDealPrompt : priorDealPrompt;
            var tint = Color.Lerp(Gold, Mint, turnMix);
            tint.a = .25f + .75f * DealEase(Mathf.Abs(ms - PlaceMs) / 40f);
            message.color = tint;
        }

        private void BuildDealPiles()
        {
            // Layer order matters: a bottom card can pass above the left pile
            // while remaining underneath the right pile that releases it.
            top = BuildPile("Top pile", 1579, out topPile);
            bottom = BuildPile("Bottom pile", 1713, out bottomPile);
        }

        private CardView BuildPile(string title, float x, out RectTransform pile)
        {
            pile = Rect(surface, title, x, 626, 108, 108 * 1.4f);
            for (int i = 3; i > 0; --i)
                Box(pile, "Stack", 0, i * 5, 108, 151, i == 2 ? Ink : Muted, art.Panel);
            return new CardView(this, pile, 0, 0, 108);
        }

        // Called after Refresh has put the actual dealt card in its final slot.
        // A timeout uses the default top draw. Rejected moves never call this.
        private void AnimateCard(bool toGuest, bool fromBottom = false)
        {
            SamplePeeks(true);
            PlayDeal(toGuest);
            dealingToGuest = toGuest;
            switchingTurn = toGuest && Game.Practice == Rules.Lesson.None &&
                !Game.Over && !Game.Round.Result.HasValue && Game.Round.CurrentTurn == Rules.Turn.Dealer;
            nextDealPrompt = message.text;
            moving = (toGuest ? guestRow : dealerRow).Last;
            // Keep the verdict off the moving wrist until the hand is back.
            if (roundResult.gameObject.activeSelf)
            {
                roundResult.gameObject.SetActive(false);
                controls[Rules.Move.Continue].Root.gameObject.SetActive(false);
            }
            returnRow = (RectTransform)moving.parent;
            returnIndex = moving.GetSiblingIndex();
            cardHome = moving.anchoredPosition;
            dealPile = fromBottom ? bottomPile : topPile;
            pileHome = dealPile.anchoredPosition;
            // All three are top-left anchored with a centered pivot. Convert
            // to surface coordinates without depending on the screen scale.
            destination = returnRow.anchoredPosition - new Vector2(
                returnRow.rect.width * .5f, -returnRow.rect.height * .5f) + cardHome;
            moving.SetParent(surface, false);
            moving.SetAsLastSibling();
            moving.SetSiblingIndex(dealPile.GetSiblingIndex() + (fromBottom ? 0 : 1));
            finishTime = GameTime + DealSeconds;
            SampleDeal(0f); // No one-frame flash in the receiving row.
        }

        private static float DealEase(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        // Progress is elapsed / DealSeconds. The existing update loop owns input and time.
        private void SampleDeal(float progress)
        {
            if (progress >= 1f) { FinishDeal(); return; }
            float ms = 160f * Mathf.Clamp01(progress);
            SampleLanding(ms);
            float u = Mathf.Clamp01((ms - PickMs) / (PlaceMs - PickMs));
            bool under = dealPile == bottomPile;
            float lift = under ? DealEase(ms / PickMs) * (1f - DealEase(u / .62f)) : 0f;
            dealPile.anchoredPosition = pileHome + new Vector2(4f, 13f) * lift;
            dealPile.localRotation = Quaternion.Euler(0f, 0f, -5f * lift);

            // The lower card slides along the felt, then clears the stack.
            // Its vertical turn toward the dealer follows the horizontal pull.
            float p = TravelEase(u);
            // Clear the adjacent top-pile caption before descending to the dealer row.
            float settle = under && destination.y < pileHome.y
                ? DealEase((p - .32f) / .68f) : p * p * (2f - p);
            float fan = 4f * p * (1f - p);
            float depth = under ? 15f * (1f - p) * (1f - p) : 0f;
            float x = Mathf.Lerp(pileHome.x, destination.x, p);
            float y = Mathf.Lerp(pileHome.y, destination.y, settle) - depth - 4f * fan;
            // Foreshorten the bottom card toward the felt as it passes the
            // upper card's index. Keep its near edge above the pile captions.
            float tilt = 0f;
            if (under)
            {
                float offset = x - topPile.anchoredPosition.x;
                tilt = DealEase((115f - offset) / 64f) * DealEase((offset + 178f) / 60f);
                y = Mathf.Lerp(y, pileHome.y - 45f, tilt);
            }
            moving.anchoredPosition = new Vector2(x, y);
            moving.localRotation = Quaternion.Euler(0f, 0f, under ? -7f * lift - 3f * fan : 3f * fan);
            float scale = Mathf.Lerp(dealPile.rect.width / moving.rect.width, 1f, DealEase(p));
            moving.localScale = new Vector3(scale, scale * (1f - .50f * tilt), 1f);
            SampleDrawHand(progress,under);
        }

        private void FinishDeal()
        {
            SampleDrawHand(1,false);
            if (!moving) return;
            SampleLanding(160f);
            dealPile.anchoredPosition = pileHome;
            dealPile.localRotation = Quaternion.identity;
            moving.SetParent(returnRow, false);
            moving.SetSiblingIndex(returnIndex);
            moving.anchoredPosition = cardHome;
            moving.localScale = Vector3.one;
            moving.localRotation = Quaternion.identity;
            moving = null;
            returnRow = dealPile = null;
            if (Game.Practice == Rules.Lesson.None && (Game.Round.Result.HasValue || Game.Over))
            {
                roundResult.gameObject.SetActive(true);
                controls[Rules.Move.Continue].Root.gameObject.SetActive(true);
            }
        }
    }
}
