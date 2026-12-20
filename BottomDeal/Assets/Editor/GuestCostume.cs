using System;
using UnityEditor;
using UnityEngine;

namespace BottomDeal.Editor
{
    // Match the sRGB fabric mask in art/club_preview.html without changing source PNGs.
    internal sealed class GuestCostume : AssetPostprocessor
    {
        public override uint GetVersion() => 2;

        private void OnPostprocessTexture(Texture2D texture)
        {
            const string root = "Assets/Characters/";
            bool jin = assetPath.StartsWith(root + "jin_hoodie_", StringComparison.Ordinal);
            bool noh = assetPath.StartsWith(root + "noh_", StringComparison.Ordinal);
            if (!jin && !noh && !assetPath.StartsWith(root + "doka_", StringComparison.Ordinal)) return;

            int rows = jin && assetPath.EndsWith("_2x2.png", StringComparison.Ordinal) ? 2 : 1;
            int height = texture.height / rows;
            int top = noh ? 0 : Mathf.RoundToInt(height * (jin ? .37f : .46f));
            var pixels = texture.GetPixels32();
            for (int y = 0; y < texture.height; y++)
            {
                // Texture rows start at the bottom. Each pose has its own neckline.
                if (height - 1 - y % height < top) continue;
                int end = (y + 1) * texture.width;
                for (int i = end - texture.width; i < end; i++)
                {
                    Color32 p = pixels[i];
                    if (p.a == 0) continue;
                    float mask = Mathf.Clamp01(16f * (p.b - p.r) / 255f - .65f)
                               * Mathf.Clamp01(6.4f - 12f * p.g / 255f);
                    if (mask == 0) continue;
                    if (noh)
                    {
                        float l = (p.r + 2*p.g + p.b) * .25f;
                        pixels[i] = new Color32(Blend(p.r,.72f*l,mask), Blend(p.g,.80f*l,mask),
                            Blend(p.b,.92f*l,mask),p.a);
                        continue;
                    }
                    pixels[i] = new Color32(
                        Blend(p.r, jin ? 1.07f * p.r : .35f * p.r + 1.35f * p.b, mask),
                        Blend(p.g, jin ? 1.26f * p.g : .85f * p.g, mask),
                        Blend(p.b, jin ? 1.29f * p.b : .63f * p.b, mask), p.a);
                }
            }
            texture.SetPixels32(pixels);
        }

        private static byte Blend(byte from, float to, float mask) =>
            (byte)Mathf.RoundToInt(Mathf.Lerp(from, Mathf.Min(255f, to), mask));
    }
}
