using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private BlackjackRound settledHand;
        private Image scoreInterval;
        private Text scoreChange;
        private float settledAt, oldFill, newFill;
        private Color settlementColor;

        // Run after the deal update. A skipped result must never appear on the next page.
        private void LateUpdate()
        {
            if (Suspended) return;
            if (ScreenPage != Page.Table || Game == null || Game.Exposed || Game.Caught ||
                !Game.Round.Result.HasValue || moving != null)
            {
                if (settledHand != null)
                {
                    scoreInterval.gameObject.SetActive(false);
                    scoreChange.gameObject.SetActive(false);
                    settledHand = null;
                }
                return;
            }

            if (settledHand != Game.Round)
            {
                if (!scoreChange)
                {
                    scoreInterval = Box(scoreBar.transform,"Round interval",0,0,1,10,Paper);
                    scoreChange = Label(surface,"",1687.5f,216,145,44,25,Paper,true,TextAnchor.MiddleRight);
                }
                settledHand = Game.Round;
                settledAt = GameTime;
                oldFill = Mathf.Clamp01((Game.Score - Game.Delta) / (float)guest.goal);
                newFill = Mathf.Clamp01(Game.Score / (float)guest.goal);
                settlementColor = Game.Round.Result == Outcome.Push ? Paper :
                    Game.Round.Result == Outcome.DealerWin ? Mint : Coral;
                scoreChange.text = Game.Round.Result == Outcome.Push ? "동점" :
                    Change(Game.Delta);
                scoreChange.gameObject.SetActive(true);
                scoreInterval.gameObject.SetActive(oldFill != newFill);
            }

            float t = GameTime - settledAt;
            if (t > .88f && !scoreChange.gameObject.activeSelf) return;
            float fade = 1f - DealEase((t - .64f) / .24f);
            var tint = settlementColor;
            tint.a = fade;
            scoreChange.color = scoreInterval.color = tint;
            float offset = 8f * (1f - DealEase(t / .24f)) * System.Math.Sign(Game.Delta);
            scoreChange.rectTransform.anchoredPosition = new Vector2(1760f, -238f - offset);
            float width = scoreBar.rectTransform.rect.width;
            float edge = Mathf.Lerp(oldFill, newFill, DealEase(t / .4f));
            var interval = scoreInterval.rectTransform;
            interval.sizeDelta = new Vector2(width * Mathf.Abs(edge - oldFill), 10f);
            interval.anchoredPosition = new Vector2(width * (oldFill + edge) * .5f, -5f);
            if (t >= .88f)
            {
                scoreInterval.gameObject.SetActive(false);
                scoreChange.gameObject.SetActive(false);
            }
        }
    }
}
