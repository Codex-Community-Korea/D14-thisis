using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // Attach once to the portrait RawImage. The game owns the catch window,
    // gaze and choice of recovery texture. No coroutine or separate clock.
    [DisallowMultipleComponent, RequireComponent(typeof(RawImage))]
    public sealed class JinReach : BaseMeshEffect
    {
        private static readonly Rect Full = new Rect(0, 0, 1, 1);
        private static readonly int[] Rows = { 0,300,400,455,475,495,535,558,580,590,627 };
        // Left elbow, moving wrist x/y, last visible finger x/y, resting fingertips x, right elbow.
        private static readonly int[,] Source = {
            {12,117,545,284,540,420,610},
            {19,203,529,364,525,419,610},
            {54,280,525,439,509,420,610},
            {70,337,532,415,530,420,610},
            {76,338,516,409,516,370,581}
        };
        // First column is elapsed game time in milliseconds.
        private static readonly int[,] Keys = {
            {  0, 12,104,561,252,588,440,610},
            { 30, 14,118,550,274,565,438,609},
            { 60, 22,152,535,313,540,430,607},
            { 90, 35,197,523,349,522,416,602},
            {116, 49,239,516,362,511,401,596},
            {138, 61,270,513,387,508,390,590},
            {158, 68,294,512,400,509,381,586},
            {180, 73,313,513,406,511,374,583},
            {206, 75,329,514,408,514,371,582},
            {230, 76,336,516,409,516,370,581},
            {250, 76,338,516,409,516,370,581}
        };
        private int frame = -1;
        private readonly float[] delta = new float[7];
        private readonly int[] xs = new int[9];
        private Texture current;

        // Call only on a live, genuine Jin sleeve attempt or Lesson.Reach.
        public void Sample(float elapsedSeconds, Texture sheet, Texture tucked)
        {
            var image = (RawImage)graphic;
            float ms = Mathf.Max(0, elapsedSeconds * 1000f);
            if (!sheet || ms >= 250)
            {
                StopReach();
                image.texture = tucked;
                return;
            }
            frame = ms < 64 ? 0 : ms < 118 ? 1 : ms < 164 ? 2 : ms < 206 ? 3 : 4;
            current = frame == 4 ? tucked : sheet;
            image.texture = current;
            image.uvRect = frame == 4 ? Full :
                new Rect((frame % 2) * .5f, frame < 2 ? .5f : 0, .5f, .5f);
            int k = 1;
            while (ms > Keys[k,0]) ++k;
            float t = Mathf.InverseLerp(Keys[k-1,0], Keys[k,0], ms);
            for (int i=0; i<7; ++i)
                delta[i] = Mathf.Lerp(Keys[k-1,i+1], Keys[k,i+1], t) - Source[frame,i];
            image.SetVerticesDirty();
        }

        // RefreshPressure selects the full caught / gaze portrait on this same tick.
        public void StopReach()
        {
            if (frame < 0) return;
            frame = -1;
            current = null;
            ((RawImage)graphic).uvRect = Full;
            graphic.SetVerticesDirty();
        }

        private Vector2 Offset(int i, int x, int y)
        {
            float arm = Mathf.Clamp01((y-455)/40f);
            float outer = Mathf.Clamp01((y-300)/190f);
            float hand = Mathf.Clamp01((y-455)/35f);
            float lower = Mathf.Clamp01((y-535)/45f);
            float dx=delta[1], dy=delta[2], reach=delta[3], lift=delta[4], slide=delta[5];
            float u=0, v=0;
            if (i<=0) u=delta[0]*outer;
            if (i==1 || i==2) { u=dx*(x<175 ? outer : arm); v=dy*hand; }
            if (i==3)
            {
                u=Mathf.Lerp(reach,slide,frame>=2 ? lower : 0)*arm;
                v=lift*hand*(frame>=2 ? 1-lower : Mathf.Min(1,(627-y)/57f));
            }
            if (i==4 && frame>0) u=Mathf.Lerp(reach,slide,.65f+lower*.35f)*arm;
            if (i==4 && frame==0) u=Mathf.Max(0,reach-16)*hand;
            if (i==5 || i==6) u=slide*arm;
            // Below the contact line, bind the resting fingers to their own cuff.
            if (frame>=1 && i<=3 && (x>=330 || (i==2 && frame==2)) && y>=580) { u=slide; v=0; }
            if (frame==1 && i==3) v=lift*hand*(1-lower);
            if (frame==1 && i==3 && y>=495) u=Mathf.Min(reach,slide+5);
            if (frame==2 && i==1 && y>=580) u=Mathf.Lerp(dx,slide,.5f);
            if (frame==1 && i==3 && y==475) u=reach*.18f;
            if (frame>=2 && i==1 && y==475) u=dx*.75f;
            if (frame==0 && i==3) v*=.8f;
            // Sheet 3028a11. Move the palm above the planted thumb without
            // pulling the lower fingers along when the hands first overlap.
            if (frame==2 && (i==3 || i==4) && y<535)
            {
                u=Mathf.Min(dx,Mathf.Lerp(dx,slide,.85f))*arm;
                v=dy*hand*(i==3 ? .65f : .4f);
            }
            if (frame==2 && i==2 && y==535) v=dy*.6f;
            if (frame==3 && i==2 && y==535) v=dy*.55f;
            if (frame==3 && i==2 && y==558) { u=Mathf.Lerp(dx,slide,.18f); v=dy*.25f; }
            if (frame==2 && i==2 && y==580) u=Mathf.Lerp(dx,slide,.4f);
            if (frame==3 && i==1 && y>=580) { u=Mathf.Lerp(dx,slide,y==580 ? .3f : .58f); v=0; }
            if (frame==3 && i==2 && y==580) { u=Mathf.Lerp(dx,slide,.35f); v=dy*.65f; }
            if (frame==2 && i==2 && y==475) u=0;
            if (frame<4 && y<=400) v=y==400 ? 2 : 4;
            if (i==7) u=delta[6]*outer;
            // Keep the planted left hand rigid, including the thumb above the fingers.
            if (frame<4 && y>=535 && x>=375 && x<=523) return new Vector2(slide,0);
            return new Vector2(u,v);
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || frame<0 || ((RawImage)graphic).texture != current) return;
            var rect = graphic.GetPixelAdjustedRect();
            var uv = ((RawImage)graphic).uvRect;
            int wx=Source[frame,1], tx=Source[frame,3];
            xs[0]=0; xs[1]=Source[frame,0]+24; xs[2]=wx-52; xs[3]=wx; xs[4]=tx;
            xs[5]=frame==0 ? 316 : tx+65; xs[6]=frame==0 ? 400 : 523;
            xs[7]=540; xs[8]=627;
            if (frame==1) xs[5]=376;
            if (frame==2) { xs[4]=375; xs[5]=439; }
            vh.Clear();
            foreach (int y in Rows)
            {
                for (int i=0; i<9; ++i)
                {
                    int x=xs[i];
                    // Follow the gap between hands instead of stretching the index finger.
                    if (frame==3 && y>=535 && i==4) x=395;
                    Vector2 shift=Offset(i-1,x,y);
                    var pos=new Vector3(rect.xMin+rect.width*(x+shift.x)/627f,
                                        rect.yMax-rect.height*(y+shift.y)/627f,0);
                    var coord=new Vector2(uv.xMin+uv.width*x/627f,uv.yMax-uv.height*y/627f);
                    int n=vh.currentVertCount;
                    vh.AddVert(pos,graphic.color,coord);
                    if (i==0 || y==0) continue;
                    vh.AddTriangle(n-10,n-9,n-1);
                    vh.AddTriangle(n-1,n-9,n);
                }
            }
        }
    }
}
