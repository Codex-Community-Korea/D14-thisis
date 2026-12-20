using System;
using System.Collections.Generic;
using BottomDeal.Rules;
using UnityEngine;

namespace BottomDeal.UI
{
    // All shapes are generated locally. The font does not contain all four card suits.
    internal sealed class TableArt : IDisposable
    {
        public readonly Sprite Panel;
        public readonly Sprite Glow, ShadowFalloff;
        public readonly Sprite Disc;
        public readonly Sprite[] Suits = new Sprite[4];
        private readonly List<Sprite> sprites = new List<Sprite>();

        public TableArt()
        {
            Panel = Make(64, (x, y) =>
            {
                float dx = Mathf.Max(Mathf.Abs(x) - .42f, 0);
                float dy = Mathf.Max(Mathf.Abs(y) - .42f, 0);
                return Mask(.56f - Mathf.Sqrt(dx * dx + dy * dy));
            }, 20);
            ShadowFalloff = Make(128, (x,y) => new Color(1,1,1,1-Mathf.SmoothStep(0,1,(x-.05f)/.91f)));
            Glow = Make(256, (x, y) =>
                new Color(1, 1, 1, Mathf.Pow(Mathf.Clamp01(1 - Mathf.Sqrt(x*x + y*y)), 2)));
            Disc = Make(64, (x, y) => Mask(.97f - Mathf.Sqrt(x*x + y*y)));
            for (int i = 0; i < Suits.Length; i++)
            {
                Suit suit = (Suit)i;
                Suits[i] = Make(128, (x, y) => Mask(Shape(suit, Mathf.Abs(x), y)));
            }
        }

        private static Color Mask(float dist) => new Color(1, 1, 1, Mathf.Clamp01(dist * 50 + .5f));

        private static float Shape(Suit suit, float x, float y)
        {
            float Circle(float cx, float cy, float radius) =>
                radius - Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (suit == Suit.Diamonds) return .94f - x * 1.26f - Mathf.Abs(y);
            float stem = Mathf.Min(-y, y + .89f, .08f + .28f * y * y - x);
            if (suit == Suit.Clubs)
                return Mathf.Max(stem, Mathf.Max(Circle(0, .46f, .47f), Circle(.44f, -.12f, .47f)));
            float v = suit == Suit.Hearts ? y : (.23f - y) / .8f;
            // Unit tangent from the tip (0, -.91) to the right lobe. Mirror via Abs(x).
            const float sideX = .65689584f, sideY = .75398134f;
            float dx = x - .435f, dy = v - .32f;
            float heart = dy < 0 && dx * sideX + dy * sideY < 0
                ? (v + .91f) * sideX - x * sideY
                : .48f - Mathf.Sqrt(dx * dx + dy * dy);
            return suit == Suit.Hearts ? heart : Mathf.Max(heart, stem);
        }

        private Sprite Make(int size, Func<float, float, Color> pixel, int edge = 0)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = pixel((2f * x + 1) / size - 1, (2f * y + 1) / size - 1);
            tex.SetPixels32(pixels);
            tex.Apply(true, true);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * .5f,
                100, 0, SpriteMeshType.FullRect, Vector4.one * edge);
            sprites.Add(sprite);
            return sprite;
        }

        public void Dispose()
        {
            foreach (var sprite in sprites)
            {
                UnityEngine.Object.Destroy(sprite.texture);
                UnityEngine.Object.Destroy(sprite);
            }
        }
    }
}
