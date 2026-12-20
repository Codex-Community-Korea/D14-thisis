using UnityEngine;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        // Read the existing face state. Neither clock ever drives a rule or blocks input.
        private struct PeekLift
        {
            private bool known, rising;
            private float start;

            public void Sample(RectTransform face, bool visible, float side, bool interrupt, float now)
            {
                if (visible && !known)
                {
                    start = now;
                    rising = true;
                }
                known = visible;
                if (!rising) return;

                float u = Mathf.Clamp01((now - start) / .18f);
                float halfHeight = face.rect.height * .5f;
                Vector2 home = new Vector2(face.rect.width * .5f, -halfHeight);
                if (interrupt || !visible || u >= 1f)
                {
                    face.anchoredPosition = home;
                    face.localScale = Vector3.one;
                    face.localRotation = Quaternion.identity;
                    rising = false;
                    return;
                }

                // Unfold from the near edge. Leave rank and suit visible on the first frame.
                float tilt = 1f - DealEase(u / .76f);
                float arc = DealEase(u / .4f) * (1f - DealEase((u - .4f) / .6f));
                float height = 1f - .26f * tilt;
                face.anchoredPosition = home + new Vector2(side * 6f * arc,
                    11f * arc - halfHeight * (1f - height));
                face.localScale = new Vector3(1f, height, 1f);
                face.localRotation = Quaternion.Euler(0f, 0f, -side * 4f * arc);
            }
        }

        private PeekLift topLift, bottomLift;

        private void SamplePeeks(bool interrupt = false)
        {
            interrupt |= Game.Exposed || Game.CutIn > 0 || Game.Round.Result.HasValue;
            topLift.Sample(top.Root, Game.TopKnown, -1f, interrupt, GameTime);
            bottomLift.Sample(bottom.Root, Game.BottomKnown, 1f, interrupt, GameTime);
        }
    }
}
