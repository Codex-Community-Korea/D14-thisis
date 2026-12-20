using BottomDeal.Rules;
using UnityEngine;

namespace BottomDeal.UI
{
    // Presentation only. Parent this to the full, persistent shelf, not a slot
    // which disappears when spent. All coordinates below use its 720 x 300 inset.
    public sealed partial class DealerTable
    {
        private CanvasGroup cabinetFx;
        private ShelfPixels shelfPixels;
        private ActiveItem cabinetKind;
        private float cabinetStart;

        private void BuildCabinetEffect(RectTransform shelf)
        {
            var stage = Rect(shelf, "Item animation", 0, 0, 720, 300);
            stage.anchorMin = stage.anchorMax = Vector2.one * .5f;
            stage.anchoredPosition = Vector2.zero;
            cabinetFx = stage.gameObject.AddComponent<CanvasGroup>();
            cabinetFx.interactable = cabinetFx.blocksRaycasts = false;
            // Cover the watch bow and the glass at the right edge of the pixel shelf.
            Box(stage,"Shelf inset",0,-44,800,344,new Color32(42,23,25,255),art.Panel);
            Box(stage,"Shelf lining",8,-36,784,328,new Color32(74,39,31,255),art.Panel);
            Box(stage,"Dark wood",12,-32,776,320,new Color32(46,28,24,255),art.Panel);
            Box(stage,"Shelf glint",26,-35,748,4,Brass);
            Box(stage,"Shelf lip",26,288,748,4,Brass);
            shelfPixels=Rect(stage,"Pixel props",0,0,720,300).gameObject.AddComponent<ShelfPixels>();
        }

        // Call once after the rules accept an item. Never gate Game.Tick or input.
        private void PlayCabinetEffect(ActiveItem item, RectTransform shelf)
        {
            if (item == ActiveItem.None) return;
            if (!cabinetFx) BuildCabinetEffect(shelf);
            var stage=(RectTransform)cabinetFx.transform;
            if (stage.parent!=shelf) stage.SetParent(shelf,false);
            stage.SetAsLastSibling();
            stage.localScale=Vector3.one*Mathf.Min(shelf.rect.width/720f,shelf.rect.height/300f);
            cabinetKind=item;
            cabinetStart=Time.unscaledTime;
            cabinetFx.gameObject.SetActive(true);
            SampleCabinetEffect();
        }

        private void StopCabinetEffect()
        {
            cabinetKind=ActiveItem.None;
            if (cabinetFx) cabinetFx.gameObject.SetActive(false);
        }

        private void SampleCabinetEffect()
        {
            if (cabinetKind==ActiveItem.None) return;
            float t=1000f*(Time.unscaledTime-cabinetStart);
            float duration=cabinetKind==ActiveItem.Whisky?850: cabinetKind==ActiveItem.TimeBank?700:780;
            if (t>=duration || Game==null || Game.RoundItem!=cabinetKind || Game.Round.Result.HasValue || Game.Over)
            {
                StopCabinetEffect();
                return;
            }
            cabinetFx.alpha=1-Mathf.SmoothStep(0,1,(t-duration+130)/130);
            shelfPixels.Display(cabinetKind==ActiveItem.Whisky,cabinetKind==ActiveItem.TimeBank,t);
        }
    }
}
