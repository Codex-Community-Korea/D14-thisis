using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private static readonly ActiveItem[] Supplies =
            { ActiveItem.Whisky, ActiveItem.TimeBank, ActiveItem.Shuffle };
        private readonly ItemHover[] shelfProps = new ItemHover[Supplies.Length];
        private RectTransform cabinet, itemTip;
        private RectTransform lessonItems, itemGuide;
        private readonly Text[] lessonDescriptions = new Text[Supplies.Length];
        private Text tipTitle, tipBody;
        private ActiveItem tipItem;

        private void BuildCabinet()
        {
            lessonItems = Rect(surface,"Practice items",0,982,1920,78);
            BuildItemHints();

            // Cover the painted props with empty sections of the same cabinet.
            ShelfDetail("Shelf back",1728,376,192,70,1602,327,6,40);
            ShelfDetail("Shelf ledge",1512,425,408,55,1416,365,80,35);
            cabinet = Rect(surface,"Shelf",1493,378,388,159);
            shelfProps[0] = RoomProp(Rect(surface,"Whisky glass",1534,365,96,98),true);
            shelfProps[1] = PixelProp(Rect(surface,"Watch",1636,366,104,102),ActiveItem.TimeBank,.37f);
            shelfProps[2] = RoomProp(Rect(surface,"Chips",1746,372,156,96),false);

            itemTip = Box(surface,"Shelf details",1196,369,328,167,Navy,art.Panel).rectTransform;
            tipTitle = Label(itemTip,"",12,10,304,45,26,Gold);
            tipBody = Label(itemTip,"",12,55,304,104,25,Paper,false);
            itemTip.gameObject.SetActive(false);
        }

        private void ShelfDetail(string name, int x, int y, int w, int h, int sx, int sy, int sw, int sh)
        {
            var image = Rect(surface,name,x,y,w,h).gameObject.AddComponent<RawImage>();
            image.texture = clubTable;
            image.uvRect = new UnityEngine.Rect(sx/1664f,1f-(sy+sh)/936f,sw/1664f,sh/936f);
            image.raycastTarget = false;
        }

        private ItemHover RoomProp(RectTransform target, bool whisky)
        {
            var visual = Rect(target,"Room detail",0,0,144,90);
            var rim = visual.gameObject.AddComponent<ShelfCutout>();
            rim.SetSource(whisky,null);
            visual.anchorMin = visual.anchorMax = Vector2.one*.5f;
            visual.anchoredPosition = Vector2.zero;
            visual.localScale = Vector3.one*1.48f;
            var detail = Rect(visual,"Original pixels",0,0,144,90).gameObject.AddComponent<ShelfCutout>();
            detail.SetSource(whisky,clubTable);
            var hover = target.gameObject.AddComponent<ItemHover>();
            hover.Bind(visual,rim,1.14f);
            return hover;
        }

        private static ItemHover PixelProp(RectTransform target, ActiveItem item, float scale)
        {
            var picture = Rect(target,ItemName(item),0,0,target.rect.width,target.rect.height);
            picture.localScale = Vector3.one*scale;
            picture.gameObject.AddComponent<ShelfPixels>().Display(item==ActiveItem.Whisky,item==ActiveItem.TimeBank,0,true);
            var rim = picture.gameObject.AddComponent<Outline>();
            rim.effectColor = Color.white;
            rim.effectDistance = new Vector2(2.4f,2.4f)/scale;
            var hover = target.gameObject.AddComponent<ItemHover>();
            hover.Bind(picture,rim);
            return hover;
        }

        private static string HintName(ActiveItem item) => item==ActiveItem.Whisky ? "위스키" : ItemName(item);

        private void BuildItemHints()
        {
            int[] edges = { 394, 736, 1124, 1590 };
            const int size = 26;
            float height = lessonItems.rect.height;
            for (int key=0; key<Supplies.Length; ++key)
            {
                var item = Supplies[key];
                int x = edges[key];
                Label(lessonItems,(key+1).ToString(),x,0,size,height,size+8,Gold);
                var icon = Rect(lessonItems,ItemName(item),x+size+6,0,height,height);
                float extent = item == ActiveItem.TimeBank ? 230f : 140f;
                PixelProp(icon,item,(height-8)/extent);
                float left = x+size+height+16;
                float width = edges[key+1]-left;
                Label(lessonItems,HintName(item),left,4,width,34,28,Paper,true,TextAnchor.MiddleLeft);
                lessonDescriptions[key] = Label(lessonItems,"",left,38,width,34,size,Muted,false,TextAnchor.MiddleLeft);
            }
        }

        private void RefreshLessonItems()
        {
            var p = guest.pressure;
            for (int i=0; i<Supplies.Length; ++i)
            {
                string effect = Supplies[i] switch
                {
                    ActiveItem.Whisky => $"의심 -{p.whiskyReduction}%p",
                    ActiveItem.TimeBank => $"적발 시간 +{p.timeBankSeconds:0.00}초",
                    _ => $"경계 시 의심 +{p.alertRisk}% → +{p.shuffleRisk}%"
                };
                lessonDescriptions[i].text = effect;
            }
        }

        private void RefreshCabinet()
        {
            foreach (var prop in shelfProps) prop.enabled = Game.CanChooseItem;
            if (Game.RoundItem == ActiveItem.None)
            {
                if (itemSound.clip == whiskySound) itemSound.Stop();
                StopCabinetEffect();
            }
            ShowItemTip(ActiveItem.None);
        }

        private void ShowItemTip(ActiveItem item)
        {
            if (tipItem == item) return;
            tipItem = item;
            itemTip.gameObject.SetActive(item != ActiveItem.None);
            if (item == ActiveItem.None) return;
            var p = guest.pressure;
            tipTitle.text = $"숫자 {System.Array.IndexOf(Supplies,item)+1}   {ItemName(item)}";
            tipBody.text = item switch
            {
                ActiveItem.Whisky => $"의심 {Game.Suspicion}% → {Mathf.Max(0,Game.Suspicion-p.whiskyReduction)}%\n지금부터 {p.whiskySeconds:0.#}초간\n빈틈으로 변경",
                ActiveItem.TimeBank => $"이번 판 적발 시간\n동작마다\n+{p.timeBankSeconds:0.00}초",
                _ => $"이번 판 경계 중\n확인과 밑장 의심\n+{p.alertRisk}% → +{p.shuffleRisk}%"
            };
        }

        private void HoverItem(Mouse mouse)
        {
            if (mouse != null && Game.CanChooseItem)
            {
                var point = mouse.position.ReadValue();
                for (int i=0; i<shelfProps.Length; ++i)
                    if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)shelfProps[i].transform,point))
                    {
                        ShowItemTip(Supplies[i]);
                        return;
                    }
            }
            ShowItemTip(ActiveItem.None);
        }

        private void UseItem(ActiveItem item)
        {
            pressed = null;
            if (moving != null || !Game.TryUseItem(item)) return;
            Refresh();
            cabinet.SetAsLastSibling();
            PlayCabinetEffect(item,cabinet);
            PlayItemSound(item);
        }

        private static string ItemName(ActiveItem item) => item switch
        {
            ActiveItem.Whisky => "서비스 위스키",
            ActiveItem.TimeBank => "회중시계",
            ActiveItem.Shuffle => "칩 셔플",
            _ => ""
        };
    }
}
