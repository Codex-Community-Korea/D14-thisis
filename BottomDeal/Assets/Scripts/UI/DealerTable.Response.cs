using BottomDeal.Rules;
using UnityEngine;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private bool responding;
        private Vector2 responseHome;
        private float lessonResponseStart;

        // Replaces the shake at the end of UpdatePressure. RefreshPressure owns
        // the existing banner text, portrait, visibility and actual cut-in clock.
        private void SampleResponse()
        {
            if (!banner.gameObject.activeSelf)
            {
                SampleTableSlap(false,0);
                if (responding)
                {
                    banner.anchoredPosition = responseHome;
                    banner.localScale = Vector3.one;
                    surface.anchoredPosition = Vector2.zero;
                    responding = false;
                }
                return;
            }

            if (!responding)
            {
                responding = true;
                responseHome = banner.anchoredPosition;
                lessonResponseStart = Time.unscaledTime;
            }
            bool lesson = Game.Practice != Lesson.None;
            bool hit = lesson ? Game.Practice == Lesson.Caught : Game.Caught;
            float t = Mathf.Max(0f, lesson ? Time.unscaledTime - lessonResponseStart :
                guest.pressure.cutInSeconds - Game.CutIn);
            SampleTableSlap(hit,t);
            float enter = DealEase(t / .095f);
            float settle = DealEase((t - .095f) / .125f);
            float release = DealEase((t - guest.pressure.cutInSeconds + .12f) / .12f);
            float impactTime = hit ? Mathf.Max(0f,t-SlapImpact) : t;
            float recoil = 1f - DealEase(impactTime / .22f);
            float dx = hit ? 0f : 19f * Mathf.Sin(t * 53f) * recoil;
            float dy = hit ? 24f - 30f * enter + 6f * settle : -8f * (1f - enter);
            float scale = hit ? .91f + .125f * enter - .035f * settle : 1f;
            banner.anchoredPosition = responseHome + new Vector2(dx, dy - 9f * release);
            banner.localScale = Vector3.one * (scale - .04f * release);
            surface.anchoredPosition = hit ?
                new Vector2(Mathf.Sin(123f*impactTime), Mathf.Sin(79f*impactTime)) * (9f * recoil) : Vector2.zero;
        }
    }
}
