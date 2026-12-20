using UnityEngine;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        // Button hit areas remain fixed throughout the entrance of each scene.
        private void SamplePage()
        {
            float t = Mathf.Max(0f, Time.unscaledTime - pageStart);
            switch (ScreenPage)
            {
                case Page.Epilogue:
                    SampleEpilogue(t);
                    break;
                case Page.Title:
                    SampleTitle(playOpening ? t : 1f);
                    break;
                case Page.Prologue:
                    prologue.anchoredPosition = new Vector2(960,-540-24*(1-DealEase(t/.4f)));
                    break;
                case Page.Intro:
                    float slide = 1-DealEase(t/.36f);
                    hero.rectTransform.anchoredPosition = new Vector2(492-80*slide,-513);
                    hero.color = new Color(1,1,1,1-.42f*slide);
                    if (fan.gameObject.activeSelf)
                    {
                        for (int i=0; i<3; ++i)
                        {
                            var card = (RectTransform)fan.GetChild(i);
                            float spread = DealEase((t-i*.04f)/.34f);
                            float side = i-1;
                            card.anchoredPosition = new Vector2(285+side*155*spread,-214-Mathf.Abs(side)*48*spread);
                            card.localRotation = Quaternion.Euler(0,0,-side*24*spread);
                        }
                    }
                    break;
                default:
                    SampleLedger(t);
                    break;
            }
        }

        private void SampleTitle(float t)
        {
            // The spade and lettering share one silhouette. Only the logo moves.
            float enter = DealEase(t/.33f);
            float settle = DealEase((t-.33f)/.22f);
            var offset = new Vector2(-28.8f,-14.4f)*(1-enter) + new Vector2(3.24f,1.92f)*(enter-settle);
            wordmark.rectTransform.anchoredPosition = new Vector2(960,-396) + offset;
            wordmark.rectTransform.localScale = Vector3.one * (1f-.06f*(1-enter)+.016f*(enter-settle));
            wordmark.color = new Color(1,1,1,enter);
        }
    }
}
