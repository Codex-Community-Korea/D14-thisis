using System;

// Source-space articulation shared by the UI layers. No Unity clock or game state.
namespace BottomDeal.UI
{
    internal static class GuestMotion
    {
        internal const int Size = 1254;
        internal static readonly int[] DokaX = { 0,110,190,280,407,556,605 };
        internal static readonly int[] DokaY = { 822,935,1010,1066,1148,1190,1254 };
        internal static readonly int[] NohX = { 0,80,175,300,430,590,625 };
        internal static readonly int[] NohY = { 860,935,1000,1040,1100,1140,1200,1254 };

        // X,Y pairs form the exposed triangle or polygon only. Concave corners
        // are triangulated explicitly so a fingernail never turns into a card.
        internal static readonly int[][] Corners = {
            new[] {211,1126,220,1104,251,1083,267,1103},
            new[] {707,1237,732,1201,735,1238},
            new[] {228,1080,265,1062,312,1055,331,1071,281,1071,274,1095},
            new[] {804,1238,842,1180,837,1238},
            new[] {676,1160,691,1152,722,1152,701,1186,705,1202,676,1202}
        };
        internal static readonly int[][] Triangles = {
            new[] {0,1,2,0,2,3}, new[] {0,1,2},
            new[] {0,1,4,1,2,4,2,3,4,0,4,5}, new[] {0,1,2},
            new[] {0,1,2,0,2,3,0,3,5,3,4,5}
        };

        private static float Unit(float t) => Math.Max(0,Math.Min(1,t));
        private static float Arc(float t) { float a=4*t*(1-t); return a*a; }
        internal readonly struct Pose
        {
            // 0,1 Doka sleeve/switch. 2,3,4 Noh sleeve/switch/hide.
            internal readonly int Id;
            internal readonly bool Noh, Left;
            private readonly float wx, wy, tx, ty;
            internal Pose(int id, float ms)
            {
                Id=id;
                Noh=id>=2;
                Left=id==0 || id==2;
                float t=Unit(ms/(Noh?700f:1100f));
                float w=Arc(t), f=Arc(t-.24f*t*(1-t));
                if (!Noh)
                {
                    wx=Left ? -8+30*w : 44-56*w;
                    wy=Left ? 3-13*w : 1-15*w;
                    tx=Left ? -5+24*f : 45-60*f;
                    ty=Left ? -6*f : -9*f;
                }
                else
                {
                    wx=Left ? 9+w : id==3 ? 25-33*w : 64-64*w;
                    tx=Left ? 14-20*f : id==3 ? 18-23*f : 46-49*f;
                    int lift=Left ? 7 : id==3 ? 8 : 11;
                    wy=-lift*w; ty=-lift*f;
                }
            }

            internal void Corner(out float x,out float y)
            {
                x=(float)Math.Floor((Left?wx:tx)+.5f);
                y=(float)Math.Floor((Left?wy:ty)+.5f);
            }

            internal void Arm(int x,int y,out float dx,out float dy)
            {
                float influence, fingers;
                if (Noh)
                {
                    influence=Unit(Math.Min(x/175f,(625-x)/35f))*Unit((y-860)/180f);
                    fingers=Unit((y-1100)/40f);
                }
                else
                {
                    float elbow=y==822?0:y==935?.23f:y==1010?.67f:1;
                    influence=elbow*(x==0?.16f:x==605?0:1);
                    fingers=y>=1190?1:y==1148?.12f:0;
                }
                dx=(wx+(tx-wx)*fingers)*influence;
                dy=(wy+(ty-wy)*fingers)*influence;
            }
        }
    }
}
