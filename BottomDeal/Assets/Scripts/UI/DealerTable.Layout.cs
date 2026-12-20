using System.Collections.Generic;
using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private static readonly Color Navy = new Color32(12, 21, 39, 255);
        private static readonly Color Ink = new Color32(21, 33, 50, 255);
        private static readonly Color Paper = new Color32(255, 249, 228, 255);
        private static readonly Color Gold = new Color32(255, 207, 119, 255);
        private static readonly Color Mint = new Color32(133, 238, 212, 255);
        private static readonly Color Coral = new Color32(255, 153, 129, 255);
        private static readonly Color Brass = new Color32(183, 134, 73, 255);
        private static readonly Color Muted = new Color32(176, 205, 199, 255);
        private static readonly Color Inactive = new Color32(26, 43, 57, 255);
        private static readonly Color DisabledInk = new Color32(134, 154, 166, 255);
        private static readonly Color Shade = new Color32(2, 13, 24, 100);

        // Coordinates use a 1920 x 1080 reference surface, measured from its top left.
        private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = Vector2.up;
            rect.anchoredPosition = new Vector2(x + w / 2, -y - h / 2);
            rect.sizeDelta = new Vector2(w, h);
            return rect;
        }

        private Image Box(Transform parent, string name, float x, float y, float w, float h, Color color,
            Sprite shape = null, float angle = 0)
        {
            var rect = Rect(parent, name, x, y, w, h);
            rect.localRotation = Quaternion.Euler(0, 0, angle);
            var image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.sprite = shape;
            if (shape == art.Panel)
            {
                image.type = Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 1.65f;
            }
            image.color = color;
            return image;
        }

        private Text Label(Transform parent, string content, float x, float y, float w, float h,
            int size, Color color, bool strong = true, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var text = Rect(parent, content.Length == 0 ? "Value" : content, x, y, w, h).gameObject.AddComponent<Text>();
            text.font = strong ? bold : regular;
            text.fontSize = size;
            text.alignment = align;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = content;
            return text;
        }

        private sealed class ControlView
        {
            public RectTransform Root;
            public Vector2 Home;
            public Image Background;
            public Text Key, Caption;
            public Color Normal, Base, Ink;
            public bool Enabled;
        }

        private static readonly Color AdvanceFill = new Color32(41,34,25,255);
        private static readonly Color AdvanceRim = new Color32(152,117,78,255);

        // Keep the entire parent clickable, including the margin around the visible button.
        private Image AdvanceFace(RectTransform hit, int w, int h, int font, out Text caption, out Text key)
        {
            var frame = Box(hit,"Brass rim",(hit.rect.width-w)/2,(hit.rect.height-h)/2,w,h,AdvanceRim,art.Panel);
            var fill = Box(frame.transform,"Inset",2,2,w-4,h-4,AdvanceFill,art.Panel);
            caption = Label(frame.transform,"",4,0,w-86,h,font,Paper);
            Box(frame.transform,"Divider",w-83,(h-28)/2,2,28,AdvanceRim);
            key = Label(frame.transform,"Enter",w-81,0,79,h,22,Gold);
            return fill;
        }

        private void Button(Move move, string key, string caption, int x, int y, int w, int h,
            Color fill, Color ink, int size = 28)
        {
            if (move == Move.Continue)
            {
                var hit = Rect(surface,move.ToString(),x,y,w,h);
                var face = AdvanceFace(hit,260,52,26,out var title,out var shortcut);
                title.text = caption;
                controls.Add(move,new ControlView { Root = hit, Home = hit.anchoredPosition, Background = face,
                    Key = shortcut, Caption = title, Normal = AdvanceFill, Ink = Paper });
                return;
            }
            var bg = Box(surface, move.ToString(), x, y, w, h, fill, art.Panel);
            var root = bg.rectTransform;
            int keyWidth = key.Length > 1 ? 88 : 44;
            const int pad = 10;
            Color cap = new Color(1,1,1,.14f);
            Box(root, "Keycap", pad, (h - 44) / 2, keyWidth, 44, cap, art.Panel);
            var keyText = Label(root, key, pad, 0, keyWidth, h, key.Length > 1 ? 24 : 27, ink);
            var value = Label(root, caption, pad + keyWidth, 0, w - 2*pad - keyWidth, h, size, ink);
            controls.Add(move, new ControlView { Root = root, Home = root.anchoredPosition, Background = bg, Key = keyText, Caption = value,
                Normal = fill, Ink = ink });
        }

        private sealed class CardView
        {
            public RectTransform Root;
            public float PreviousX, SlotX;
            private readonly Image face, suit, corner;
            private readonly Text rank;
            private readonly GameObject back;

            public CardView(DealerTable ui, Transform parent, float x, float y, float width, int? rankSize = null)
            {
                float height = width * 1.4f;
                Root = Rect(parent, "Card", x, y, width, height);
                ui.Box(Root,"Shadow",2,7,width,height,Shade,ui.art.Panel);
                face = ui.Box(Root,"Paper",0,0,width,height,Paper,ui.art.Panel);
                rank = ui.Label(Root,"",1,4,width*.42f,width*.35f,rankSize ?? (int)(width*.29f),Navy);
                corner = ui.Box(Root,"Suit",width*.1f,width*.36f,width*.2f,width*.2f,Navy);
                suit = ui.Box(Root,"Pip",width*.235f,width*.555f,width*.62f,width*.62f,Navy);
                var inset = ui.Box(Root,"Reverse",5,5,width-10,height-10,Brass,ui.art.Panel);
                back = inset.gameObject;
                ui.Box(inset.transform,"Inlay",2,2,width-14,height-14,Ink,ui.art.Panel);
                float side = width * .52f;
                float midY = height * .5f - 5;
                ui.Box(inset.transform,"Spade",width*.54f-5-side/2,midY-side/2,
                    side,side,Gold,ui.art.Suits[(int)Suit.Spades],-10);
                ui.Box(inset.transform,"Upper streak",width*.13f-5,midY+width*.055f,
                    width*.19f,width*.036f,Brass);
                ui.Box(inset.transform,"Lower streak",width*.19f-5,midY+width*.13f,
                    width*.13f,width*.036f,Brass);
            }

            public void Show(TableArt art, Card? card)
            {
                face.color = card.HasValue ? Paper : Navy;
                back.SetActive(!card.HasValue);
                rank.enabled = corner.enabled = suit.enabled = card.HasValue;
                if (!card.HasValue) return;
                var c = card.Value;
                rank.text = c.Rank switch { 1 => "A", 11 => "J", 12 => "Q", 13 => "K", _ => c.Rank.ToString() };
                rank.color = corner.color = suit.color = c.Suit == Suit.Diamonds || c.Suit == Suit.Hearts
                    ? new Color32(193,44,57,255) : Ink;
                suit.sprite = corner.sprite = art.Suits[(int)c.Suit];
            }
        }

        private sealed class Row
        {
            private readonly List<CardView> cards = new List<CardView>();
            private readonly RectTransform root;
            private readonly Text total, title;
            private readonly Image rim;
            private readonly Color active;
            private int visibleCount;
            private string priorSum, nextSum;
            private Color priorInk, nextInk;
            private bool wasActive, isActive;
            public RectTransform Last { get; private set; }
            public CardView At(int index) => cards[index];

            public Row(DealerTable ui, string name, float y, Color accent)
            {
                active = accent;
                root = Rect(ui.surface, name, 480, y, 960, 128);
                rim = ui.Box(root,"Turn",0,28,178,72,accent,ui.art.Panel);
                ui.Box(root,"Label",3,31,172,66,new Color32(7,45,48,255),ui.art.Panel);
                title = ui.Label(root,name,9,28,84,72,28,Paper);
                total = ui.Label(root,"",88,28,78,72,43,Paper);
            }

            public void Show(DealerTable ui, IReadOnlyList<Card> hand, int sum, bool turn)
            {
                if (this == ui.guestRow)
                {
                    title.text = ui.guest.displayName;
                    ui.priorDealPrompt = ui.message.text;
                }
                visibleCount = hand.Count;
                priorSum = total.text;
                priorInk = total.color;
                wasActive = isActive;
                isActive = turn;
                total.text = nextSum = sum.ToString();
                total.color = nextInk = Blackjack.IsBust(sum) ? Coral : Paper;
                title.color = turn ? active : Muted;
                rim.color = turn ? active : new Color32(60,119,111,255);
                const int width = 92;
                while (cards.Count < hand.Count) cards.Add(new CardView(ui,root,0,0,width,28));
                float gap = Mathf.Min(width + 6, 502f / Mathf.Max(1,hand.Count-1));
                for (int i = 0; i < cards.Count; i++)
                {
                    var card = cards[i];
                    card.Root.gameObject.SetActive(i < hand.Count);
                    if (i >= hand.Count) continue;
                    card.Show(ui.art,hand[i]);
                    card.Root.localRotation = Quaternion.identity;
                    card.PreviousX = card.Root.anchoredPosition.x;
                    card.SlotX = 480 + (i-(hand.Count-1)*.5f)*gap;
                    card.Root.anchoredPosition = new Vector2(card.SlotX,-64);
                    Last = card.Root;
                }
            }

            public void SampleLanding(bool receiving, float slide, bool placed, float turnMix)
            {
                if (receiving)
                {
                    // The last view is parented to the felt and follows the dealing hand.
                    for (int i = 0; i < visibleCount - 1; ++i)
                    {
                        var card = cards[i];
                        var at = card.Root.anchoredPosition;
                        at.x = Mathf.Lerp(card.PreviousX, card.SlotX, slide);
                        card.Root.anchoredPosition = at;
                    }
                    total.text = placed ? nextSum : priorSum;
                    total.color = placed ? nextInk : priorInk;
                }
                if (wasActive == isActive) return;
                float weight = isActive ? turnMix : 1f - turnMix;
                title.color = Color.Lerp(Muted, active, weight);
                rim.color = Color.Lerp(new Color32(60,119,111,255), active, weight);
            }
        }
    }
}
