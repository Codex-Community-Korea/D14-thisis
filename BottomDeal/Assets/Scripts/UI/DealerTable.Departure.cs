using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        public Texture2D dealerGrip;
        public Texture2D departureStreet, departureDoors;
        private RectTransform departure, tableView, document, flap, doors, street;
        private Image fade, foldBack;
        private readonly RectTransform[] paperHands = new RectTransform[2];
        private Vector2 releaseOrigin;
        private Image departureShade;

        private void BeginDeparture()
        {
            if (departure == null) BuildDeparture();
            // Carry the signed sheet itself so every playthrough retains its actual totals.
            releaseOrigin = ledgerStack.anchoredPosition;
            ledger.SetParent(document,false);
            ledger.SetSiblingIndex(0);
            ledger.anchoredPosition = new Vector2(460,-316);
            ScreenPage = Page.Departure;
            pageStart = GameTime;
            departure.gameObject.SetActive(true);
            muteButton.gameObject.SetActive(false);
            SampleDeparture(0);
        }

        private void BuildDeparture()
        {
            departure = Rect(menu,"Departure",0,0,1920,1080);
            street = Rect(departure,"Dawn",0,0,1920,1080);
            var streetImage = street.gameObject.AddComponent<RawImage>();
            streetImage.texture = departureStreet;
            streetImage.raycastTarget = false;

            doors = Rect(departure,"Brass doorway",0,0,1920,1080);
            var doorsImage = Rect(doors,"Door leaves",0,-30,1920,1140).gameObject.AddComponent<RawImage>();
            doorsImage.texture = departureDoors;
            doorsImage.raycastTarget = false;

            tableView = Rect(departure,"Last look",0,0,1920,1080);
            float hRoom = 1920f * clubTable.height / clubTable.width;
            Rect(tableView,"Room",0,(1080-hRoom)/2,1920,hRoom).gameObject.AddComponent<RawImage>().texture = clubTable;
            departureShade = Box(tableView,"Shade",0,0,1920,1080,Shade);

            document = Rect(tableView,"Release",500,56,920,632);
            flap = Rect(document,"Fold",0,0,920,316);
            flap.pivot = new Vector2(.5f,0);
            flap.anchoredPosition = new Vector2(460,-316);
            foldBack = Box(flap,"Back",0,0,920,316,new Color32(241,225,189,255));
            Box(foldBack.transform,"Trim",28,24,864,5,Brass);
            for (int i=0; i<2; i++)
            {
                var hand = Rect(document,"Hand",i==0 ? -346 : 786,448,480,720).gameObject.AddComponent<RawImage>();
                paperHands[i] = hand.rectTransform;
                hand.texture = dealerGrip;
                if (i==1) hand.uvRect = new Rect(1,0,-1,1);
                hand.raycastTarget = false;
            }
            fade = Box(departure,"Fade",0,0,1920,1080,Navy);
        }

        private void SampleDeparture(float t)
        {
            if (t < 1.37f) SetMusicVolume(.2f * (1-DealEase(t/1.37f)));
            else if (music.clip != morningMusic) SetMusic(morningMusic,MorningVolume);
            float fold = DealEase((t-.28f)/.54f);
            float pocket = DealEase((t-.87f)/.59f);
            float turn = DealEase((t-1.37f)/.62f);
            float walk = DealEase((t-1.9f)/1.8f);
            float take = DealEase((t-.075f)/.385f);
            float cosine = Mathf.Cos(Mathf.PI*fold);
            ledger.GetComponent<RectMask2D>().padding = new Vector4(0,0,0,316*(1-Mathf.Max(0,cosine)));
            foldBack.gameObject.SetActive(cosine<0);
            flap.localScale = new Vector3(1,cosine,1);
            document.localScale = Vector3.one*(1-.26f*take);
            // Meet the signed page at the actual settled position before lifting it.
            float carry = DealEase((t-.075f)/.235f);
            departureShade.color = Color.Lerp(new Color(.008f,.035f,.05f,.69f),Shade,carry);
            var target = new Vector2(960+260*pocket,-372-134*take-840*pocket);
            document.anchoredPosition = Vector2.Lerp(releaseOrigin,target,carry)
                + Vector2.up*(72*carry*(1-carry));
            for (int i=0;i<2;++i)
            {
                float reach = 1-DealEase((t-i*.018f)/.104f);
                paperHands[i].anchoredPosition = new Vector2(i==0 ? -106-50*reach : 1026+50*reach,
                    -808-378*reach);
            }
            // RectMask2D clips along screen axes. Tilt only the closed sheet.
            ledger.gameObject.SetActive(t < .82f);
            float tilt = DealEase((t-.82f)/.22f);
            document.localRotation = Quaternion.Euler(0,0,-4*tilt-21*pocket);
            tableView.anchoredPosition = new Vector2(960-1920*turn,-540);
            float bob = 9*Mathf.Sin(walk*5*Mathf.PI);
            doors.anchoredPosition = new Vector2(960+1920*(1-turn),-540+bob);
            doors.localScale = Vector3.one*(1+2.5f*walk);
            street.localScale = Vector3.one*(1+.21f*walk);
            fade.color = new Color(Navy.r,Navy.g,Navy.b,DealEase((t-3.65f)/.44f));
        }

        private void UpdateDeparture()
        {
            float t = GameTime - pageStart;
            // A burst that opened the exit should not also skip the entire departure.
            bool skip = t >= .28f && (Keyboard.current?.enterKey.wasPressedThisFrame == true ||
                Mouse.current?.leftButton.wasPressedThisFrame == true);
            if (t < 4.1f && !skip)
            {
                SampleDeparture(t);
                return;
            }
            RestoreDepartureLedger();
            ShowPage(Page.Epilogue);
        }

        private void RestoreDepartureLedger()
        {
            ledger.SetParent(resultScene,false);
            ledger.gameObject.SetActive(true);
            ledger.SetAsFirstSibling();
            ledger.GetComponent<RectMask2D>().padding = Vector4.zero;
            departure.gameObject.SetActive(false);
        }
    }
}
