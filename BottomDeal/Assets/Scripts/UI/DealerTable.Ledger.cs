using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private int[] clearScores;
        private RectTransform resultScene, ledgerStack, ledger;
        private Text[] records, totals;
        private Image[] marks;
        private Text balance, resultStory, ledgerHeading;
        private RectTransform storyShade;
        private Image seal;
        private RectTransform winnerSignature, approval;

        private void BuildLedger()
        {
            resultScene = Rect(menu,"Settlement",0,0,1920,1080);
            var red = new Color32(157,45,47,255);
            var formInk = new Color32(32,57,51,255);
            var ivory = new Color32(247,238,217,255);
            var band = new Color32(209,216,197,255);
            var rule = new Color32(113,134,124,150);
            const TextAnchor left = TextAnchor.MiddleLeft;
            const TextAnchor right = TextAnchor.MiddleRight;

            // Lay out the paper at native scale so text uses the same pixel grid as the result copy.
            ledgerStack = Rect(resultScene,"Ledger stack",225,204,920,632);
            Box(ledgerStack,"Ledger shadow",-17,24,969,640,new Color32(12,31,26,220),null,2.2f);
            var book = Box(ledgerStack,"Back ledger",-20,16,965,639,new Color32(46,73,64,255),null,2.2f);
            Box(book.transform,"Spine",5,5,14,628,new Color32(36,58,52,255));
            var pages = Box(ledgerStack,"Pages",-6,12,938,628,new Color32(171,154,116,255),null,-1.3f);
            Box(pages.transform,"Top page",0,0,938,620,new Color32(224,211,177,255));
            for (int y=47; y<620; y+=45)
                Box(pages.transform,"Page rule",0,y,938,1,new Color32(138,144,111,75));

            ledger = Rect(ledgerStack,"Debt ledger",0,0,920,632);
            ledger.gameObject.AddComponent<RectMask2D>();
            var paper = Rect(ledger,"Folded paper",0,0,920,632).gameObject.AddComponent<LedgerPaperGraphic>();
            paper.raycastTarget = false;
            Label(ledger,"별실 채무 장부",62,33,700,32,23,formInk,true,left);
            Label(ledger,"채무 탕감 문서",60,60,720,52,47,formInk,true,left);
            Box(ledger,"Double rule",62,127,796,2,rule);
            Box(ledger,"Double rule",62,132,796,1,rule);

            Box(ledger,"Creditor band",62,149,168,38,band);
            Box(ledger,"Debtor band",459,149,168,38,band);
            Box(ledger,"Terms band",62,187,168,39,band);
            Label(ledger,"채권자",76,149,154,38,24,formInk,true,left);
            Label(ledger,"카지노",244,149,215,38,24,formInk,false,left);
            Label(ledger,"채무자",473,149,154,38,24,formInk,true,left);
            Label(ledger,"별실 딜러",641,149,217,38,24,formInk,false,left);
            Label(ledger,"탕감 조건",76,187,154,39,24,formInk,true,left);
            Label(ledger,"세 손님의 목표액 달성 및 회장 결재 시 전액 탕감",244,187,603,39,24,formInk,false,left);
            foreach (int y in new[] { 149, 187, 226 }) Box(ledger,"Terms rule",62,y,796,1,rule);
            foreach (int x in new[] { 62, 230, 858 }) Box(ledger,"Terms rule",x,149,1,78,rule);
            foreach (int x in new[] { 459, 627 }) Box(ledger,"Terms rule",x,149,1,38,rule);

            Label(ledger,"승부 기록",62,237,796,33,24,formInk,true,left);
            Box(ledger,"Record heading band",62,272,796,37,band);
            Box(ledger,"Record number band",62,309,122,135,new Color32(117,136,124,20));
            Label(ledger,"순번",62,272,122,37,24,formInk);
            Label(ledger,"손님",198,272,350,37,24,formInk,true,left);
            Label(ledger,"최종 테이블 자금",615,272,226,37,24,formInk,true,right);
            foreach (int x in new[] { 62, 184, 599, 858 }) Box(ledger,"Record rule",x,272,1,172,rule);
            Box(ledger,"Record rule",62,272,796,1,rule);

            clearScores = new int[guests.Length];
            records = new Text[guests.Length];
            totals = new Text[guests.Length];
            marks = new Image[guests.Length];
            for (int i=0; i<records.Length; i++)
            {
                int y = 309 + 45*i;
                Box(ledger,"Record rule",62,y,796,1,rule);
                Label(ledger,$"{i+1:00}",62,y,122,45,24,formInk);
                records[i] = Label(ledger,"",198,y,135,45,30,formInk,true,left);
                totals[i] = Label(ledger,"",608,y,233,45,30,formInk,true,right);
                totals[i].horizontalOverflow = HorizontalWrapMode.Wrap;
                totals[i].resizeTextForBestFit = true;
                totals[i].resizeTextMinSize = 28;
                totals[i].resizeTextMaxSize = 30;
                marks[i] = Box(ledger,"Win",499,y+9,76,27,red,null,7-i*5);
                Box(marks[i].transform,"Ink",2,2,72,23,ivory);
                Label(marks[i].transform,"승 리",0,0,76,27,21,red);
            }
            Box(ledger,"Record rule",62,444,796,1,rule);

            Box(ledger,"Approval heading band",62,486,796,35,band);
            Label(ledger,"남은 빚",78,486,380,35,24,formInk,true,left);
            Label(ledger,"회장 결재",477,486,360,35,24,formInk,true,left);
            foreach (int y in new[] { 486, 521, 592 }) Box(ledger,"Approval rule",62,y,796,1,rule);
            foreach (int x in new[] { 62, 461, 858 }) Box(ledger,"Approval rule",x,486,1,107,rule);

            var signatureInk = new Color32(83,44,33,255);
            winnerSignature = BuildSignature(ledger,346,399,signatureInk);
            approval = Rect(ledger,"Chairman approval",477,521,204,71);
            Label(approval,"노정문",0,0,82,71,28,formInk,true,left);
            BuildSignature(approval,88,14,signatureInk);
            winnerSignature.gameObject.SetActive(false);
            approval.gameObject.SetActive(false);

            seal = Box(ledger,"Chairman seal",746,519,74,70,red,null,11);
            Box(seal.transform,"Border gap",3,3,68,64,ivory);
            Box(seal.transform,"Border inner",5,5,64,60,red);
            Box(seal.transform,"Seal face",7,7,60,56,ivory);
            Label(seal.transform,"회장\n탕감",0,0,74,70,21,red);
            balance = Label(ledger,"$0",78,521,370,71,54,red,true,left);

            ledgerHeading = Label(resultScene,"",1237,291,610,90,70,Paper,true,left);
            storyShade = Box(resultScene,"Story shade",1219,385,616,238,new Color32(8,15,29,166),art.Panel).rectTransform;
            storyShade.pivot = new Vector2(0,1);
            storyShade.anchoredPosition = new Vector2(1219,-385);
            resultStory = Label(resultScene,"",1237,403,580,202,35,Paper,false,TextAnchor.UpperLeft);
            resultStory.horizontalOverflow = HorizontalWrapMode.Wrap;
            resultStory.lineSpacing = 1.15f;
        }

        private RectTransform BuildSignature(Transform parent, float x, float y, Color ink)
        {
            var signature = Rect(parent,"Signature",x,y,116,44);
            // Connected pen strokes are shared by the victory row and the approval.
            Vector2[][] strokes =
            {
                new Vector2[] { new(11,12), new(8,23), new(29,19), new(23,25), new(21,31),
                    new(3,35), new(33,29), new(44,23) },
                new Vector2[] { new(35,13), new(54,8), new(46,13), new(40,24), new(47,17),
                    new(53,22), new(60,16), new(70,6), new(63,22), new(58,27), new(53,25),
                    new(49,28), new(49,34), new(57,36), new(64,30), new(60,26) },
                new Vector2[] { new(77,8), new(94,4), new(87,14), new(72,18), new(77,8) },
                new Vector2[] { new(68,24), new(99,17), new(83,21), new(80,28), new(72,31),
                    new(76,36), new(92,32), new(113,22) }
            };
            const float weight = 3.4f;
            foreach (var stroke in strokes)
            {
                for (int i=1; i<stroke.Length; i++)
                {
                    Vector2 midpoint = (stroke[i-1] + stroke[i]) * .5f;
                    Vector2 delta = stroke[i] - stroke[i-1];
                    float length = delta.magnitude + weight;
                    float angle = -Mathf.Atan2(delta.y,delta.x) * Mathf.Rad2Deg;
                    Box(signature,"Ink stroke",midpoint.x-length/2,midpoint.y-weight/2,length,weight,ink,null,angle);
                }
            }
            return signature;
        }

        private void ShowLedger(bool failed, bool ending)
        {
            clearScores[StageIndex] = failed ? 0 : Game.Score;
            ledgerHeading.text = failed ? "승부 실패" : ending ? "빚 전액 탕감" : "목표 달성";
            for (int i=0; i<records.Length; i++)
            {
                bool won = clearScores[i]>0;
                records[i].text = won ? guests[i].displayName : "";
                totals[i].text = won ? Funds(clearScores[i]) : "";
                marks[i].gameObject.SetActive(won);
                marks[i].transform.localScale = Vector3.one;
            }
            resultStory.color = failed ? Coral : Paper;
            resultStory.text = failed ?
                (Game.Exposed ? "의심이 100%에 도달해 발각됐습니다." : Game.Bankrupt ? "파산했습니다. 테이블 자금이 모두 소진됐습니다." :
                    "마지막 라운드까지 목표액을 모으지 못했습니다.") +
                $"\n{guest.displayName}전     {Funds(Game.Score)}    /    목표 {Funds(guest.goal)}" :
                ending ? "카지노 회장 노 선생이\n탕감 문서에 인장을 찍었다.\n그가 돌려준 문서에\n남은 빚은 0이었다." :
                StageIndex == 0 ? "" :
                clearScores[0] == 0 ? "탕감 문서에 백태건의 이름이 올랐다.\n지배인이 노 선생 앞으로 문서를 밀었다." :
                    "탕감 문서에 진우와\n백태건의 이름이 올랐다.\n마지막 한 칸을 남긴 문서를\n지배인이 노 선생 앞으로 밀었다.";
            storyShade.sizeDelta = new Vector2(616, Mathf.Min(resultStory.preferredHeight,202) + 36);
        }

        private void SampleLedger(float t)
        {
            bool ending = ScreenPage == Page.Ending;
            if (ending && t>=.48f) signedOff = true;
            if (signedOff) t = Mathf.Max(t,.48f);
            if (ledger.parent != ledgerStack)
            {
                ledger.SetParent(ledgerStack,false);
                ledger.anchoredPosition = new Vector2(460,-316);
            }
            ledgerStack.anchoredPosition = new Vector2(685,-520-20*(1-DealEase(t/.24f)));
            bool failed = ScreenPage == Page.Failed;
            // ShowPage resets dusk on each transition. Leave all controls above it.
            if (failed && Game.Bankrupt && !Game.Exposed)
            {
                float dim = .69f + .12f*DealEase(t/.145f) + .13f*DealEase((t-.145f)/.275f);
                dusk.color = new Color(.008f,.035f,.05f,dim);
            }
            float buttonY = failed ? -629 : !ending && StageIndex == 0 ? -455 : -685;
            primary.rectTransform.anchoredPosition = new Vector2(1454,buttonY);
            home.rectTransform.anchoredPosition = new Vector2(1786,buttonY);
            if (!failed)
            {
                var mark = marks[StageIndex];
                mark.gameObject.SetActive(t>=.13f);
                mark.transform.localScale = Vector3.one * (1.5f-.5f*DealEase((t-.13f)/.14f));
            }
            winnerSignature.gameObject.SetActive(ending && t>=.13f);
            approval.gameObject.SetActive(ending && t>=.32f);
            seal.gameObject.SetActive(ending && t>=.32f);
            seal.transform.localScale = Vector3.one * (1.6f-.6f*DealEase((t-.32f)/.16f));
            bool revealBalance = ending && signedOff;
            balance.gameObject.SetActive(revealBalance);
            bool showStory = (!ending || revealBalance) && resultStory.text.Length > 0;
            storyShade.gameObject.SetActive(showStory);
            resultStory.gameObject.SetActive(showStory);
        }
    }

    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class LedgerPaperGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = rectTransform.rect;
            const float fold = 58;
            const float foldHeight = 47;
            float left = area.xMin, right = area.xMax, top = area.yMax, bottom = area.yMin;
            var light = new Color32(247,238,217,255);
            var shaded = new Color32(232,219,185,255);

            mesh.AddVert(new Vector2(left,top),light,Vector2.zero);
            mesh.AddVert(new Vector2(right-fold,top),light,Vector2.zero);
            mesh.AddVert(new Vector2(right,top-foldHeight),light,Vector2.zero);
            mesh.AddVert(new Vector2(right,bottom),shaded,Vector2.zero);
            mesh.AddVert(new Vector2(left,bottom),shaded,Vector2.zero);
            mesh.AddTriangle(0,1,2);
            mesh.AddTriangle(0,2,3);
            mesh.AddTriangle(0,3,4);

            mesh.AddVert(new Vector2(right-fold-4,top),new Color32(104,122,108,70),Vector2.zero);
            mesh.AddVert(new Vector2(right,top-foldHeight-4),new Color32(104,122,108,35),Vector2.zero);
            mesh.AddVert(new Vector2(right-fold-4,top-foldHeight-4),new Color32(104,122,108,75),Vector2.zero);
            mesh.AddTriangle(5,6,7);

            mesh.AddVert(new Vector2(right-fold,top),new Color32(190,200,175,255),Vector2.zero);
            mesh.AddVert(new Vector2(right,top-foldHeight),new Color32(175,187,163,255),Vector2.zero);
            mesh.AddVert(new Vector2(right-fold,top-foldHeight),new Color32(112,135,121,255),Vector2.zero);
            mesh.AddTriangle(8,9,10);
        }
    }
}
