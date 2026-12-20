using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        public Texture2D clubTable;
        private static readonly Color Plaque = new Color32(8, 15, 29, 219);

        private void BuildTable()
        {
            var backdrop = Box(transform,"Backdrop",0,0,0,0,Navy).rectTransform;
            backdrop.anchorMin = Vector2.zero;
            backdrop.anchorMax = Vector2.one;
            backdrop.offsetMin = backdrop.offsetMax = Vector2.zero;
            surface = Rect(transform,"Table",0,0,1920,1080);
            surface.anchorMin = surface.anchorMax = Vector2.one * .5f;
            surface.anchoredPosition = Vector2.zero;
            surface.gameObject.AddComponent<RectMask2D>();
            DrawRoom();

            OutlinePile(Label(surface,"BOTTOM DEAL",68,42,408,56,41,Gold,true,TextAnchor.MiddleLeft));
            roundCount = Label(surface,"",70,96,410,44,28,Paper,true,TextAnchor.MiddleLeft);
            OutlinePile(roundCount);

            StatusPanel("Ledger",1492,66,390,204);
            StatusIcon("Chips",1510,82,Gold,"..####..",".#....#.","#......#",".######.","#..##..#",".######.","#..##..#",".######.");
            Label(surface,"테이블 자금",1554,73,144,50,25,Paper,false,TextAnchor.MiddleLeft);
            score = Label(surface,"",1698,72,166,50,34,Paper,true,TextAnchor.MiddleRight);
            scoreBar = Meter(1510,134,189,Gold);
            progress = Label(surface,"",1705,116,159,44,25,Gold,true,TextAnchor.MiddleRight);
            Box(surface,"Rule",1510,164,354,2,Brass);

            guestRow = new Row(this,guest.displayName,623,Gold);
            dealerRow = new Row(this,"딜러",762,Mint);

            Box(surface,"Deck shade",1579,555,242,51,Plaque,art.Panel);
            deckCount = Label(surface,"",1579,555,242,51,27,Paper);
            BuildDealPiles();
            OutlinePile(Label(surface,"윗장",1579,802,108,42,26,Paper));
            OutlinePile(Label(surface,"밑장",1713,802,108,42,26,Paper));

            // Keep both corners of the felt clear for the dealer's hands.
            message = Label(surface,"",340,900,1240,78,32,Gold);
            message.horizontalOverflow = HorizontalWrapMode.Wrap;
            message.resizeTextForBestFit = true;
            message.resizeTextMinSize = 26;
            message.resizeTextMaxSize = 32;
            roundResult = Label(surface,"",340,900,1240,78,36,Paper);
            roundResult.horizontalOverflow = HorizontalWrapMode.Wrap;
            roundResult.resizeTextForBestFit = true;
            roundResult.resizeTextMinSize = 26;
            roundResult.resizeTextMaxSize = 36;
            OutlinePile(message);
            OutlinePile(roundResult);
            var felt = new Color32(6,34,39,215);
            const int y = 989, h = 64;
            Button(Move.PeekTop,"Q","윗장 확인",410,y,196,h,felt,Paper,26);
            Button(Move.TakeTop,"W","윗장 빼기",616,y,196,h,felt,Paper,26);
            Button(Move.PeekBottom,"E","밑장 확인",836,y,196,h,felt,Paper,26);
            Button(Move.TakeBottom,"R","밑장 빼기",1042,y,196,h,felt,Gold,26);
            Button(Move.Catch,"Space","속임수 적발",1260,y,250,h,felt,Paper,26);
            Button(Move.Continue,"Enter","다음 라운드",810,y,300,h,Gold,Ink,29);
            BuildPressure();
        }

        private void StatusPanel(string name, int x, int y, int width, int height)
        {
            Box(surface,name,x,y,width,height,new Color32(5,22,29,244),art.Panel);
            Box(surface,name+" top",x+9,y,width-18,2,Brass);
            Box(surface,name+" base",x+9,y+height-2,width-18,2,Brass);
        }

        // Merge adjacent pixels into a single stroke for each row of the small HUD icons.
        private void StatusIcon(string name, int x, int y, Color tint, params string[] rows)
        {
            var icon = Rect(surface,name,x,y,rows[0].Length*4,rows.Length*4);
            for (int row=0; row<rows.Length; row++)
            {
                string line = rows[row];
                for (int i=0; i<line.Length; i++)
                {
                    if (line[i]!='#') continue;
                    int first = i;
                    while (i+1<line.Length && line[i+1]=='#') i++;
                    Box(icon,"Stroke",first*4,row*4,(i-first+1)*4,4,tint);
                }
            }
        }

        private void DrawRoom()
        {
            const float width = 1920;
            float height = width * clubTable.height / clubTable.width;
            var room = Rect(surface,"Club table",0,(1080-height)/2,width,height).gameObject.AddComponent<RawImage>();
            room.raycastTarget = false;
            room.texture = clubTable;
            lightWash = Box(surface,"Backlight",534,-168,852,852,Color.white,art.Glow);
            Box(surface,"Contact",568,474,784,170,new Color(0,.015f,.055f,.92f),art.Glow);
            portrait = Rect(surface,"Guest portrait",655,6,610,610).gameObject.AddComponent<RawImage>();
            jinReach = portrait.gameObject.AddComponent<JinReach>();
            portrait.raycastTarget = false;
            portrait.texture = guest.idlePortrait;
        }
    }
}
