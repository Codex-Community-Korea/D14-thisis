using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private Stage readoutStage;
        private bool readoutStageDeal;
        private int shownRisk;
        private float riskStart, lookStart;
        private Gaze shownLook;
        private Text riskStep;
        private Image lookLine;

        // Call after UpdateCountdown. The visible meter and percentages always remain current.
        private void SampleReadout()
        {
            if (!riskStep)
            {
                riskStep = Label(surface,"",1768,218,96,44,23,Paper);
                lookLine = Box(surface,"Look underline",1699,217,58,3,Paper);
            }
            float now = Time.unscaledTime;
            bool choice = (Game.Practice == Lesson.None || Game.PracticingDeal) && !Game.Over && !Game.Round.Result.HasValue;
            if (readoutStage != Game || !choice || readoutStageDeal != Game.PracticingDeal)
            {
                readoutStage = Game;
                readoutStageDeal = Game.PracticingDeal;
                shownRisk = Game.Suspicion;
                shownLook = Game.Look;
                riskStart = lookStart = now - 1f;
            }
            if (shownRisk != Game.Suspicion)
            {
                int delta = Game.Suspicion - shownRisk;
                shownRisk = Game.Suspicion;
                riskStart = now;
                riskStep.text = $"{delta:+#;-#}%";
                riskStep.color = delta > 0 ? Coral : Mint;
            }
            if (shownLook != Game.Look)
            {
                shownLook = Game.Look;
                lookStart = now;
            }
            float age = now - riskStart;
            riskStep.enabled = choice && age < .64f;
            if (riskStep.enabled)
            {
                var tint = riskStep.color;
                tint.a = 1f - DealEase((age - .40f)/.24f);
                riskStep.color = tint;
                riskStep.rectTransform.anchoredPosition = new Vector2(1816,-240-7*(1-DealEase(age/.17f)));
            }
            float u = (now - lookStart) / .46f;
            lookLine.enabled = choice && u < 1f;
            if (lookLine.enabled)
            {
                float width = 58f * DealEase(u/.36f) * (1f-DealEase((u-.52f)/.48f));
                float x = shownLook == Gaze.Alert ? 1699 + width/2 :
                    shownLook == Gaze.Gap ? 1757 - width/2 : 1728;
                lookLine.rectTransform.sizeDelta = new Vector2(width,3f);
                lookLine.rectTransform.anchoredPosition = new Vector2(x,-218.5f);
                lookLine.color = gaze.color;
            }
            float remaining = Game.Seconds;
            bool urgent = Game.Practice == Lesson.None && choice && remaining > 0 && remaining <= 3f && Game.CutIn <= 0 && Game.Slow <= 0;
            float beat = urgent ? Mathf.Sin(Mathf.PI * (Mathf.Ceil(remaining) - remaining)) : 0f;
            if (urgent)
                timeBar.color = clock.color = Color.Lerp(new Color32(255,105,90,255),new Color32(255,188,158,255),beat*beat);
        }
    }
}
