using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // Rasterize only the moving UI geometry, in shelf-local units. Coalesce
    // adjacent cells into one quad. No texture readback, asset or render camera.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ShelfPixels : MaskableGraphic
    {
        private enum Prop { Whisky, Watch, Chips }
        private Prop prop;
        private float time;
        private bool icon;
        private const int Cell=5;
        private static readonly Color32[] Palette={
            new(0,0,0,0),new(19,17,34,255),new(255,245,208,255),new(252,194,81,255),
            new(161,95,46,255),new(40,37,55,255),new(141,52,22,255),new(224,99,21,255),
            new(255,162,43,255),new(255,222,148,255),new(120,221,216,255),new(215,56,65,255),
            new(128,36,62,255),new(64,117,186,255),new(31,54,117,255),new(78,72,78,255)
        };

        internal void Display(bool whisky,bool watch,float ms,bool shelfIcon=false)
        {
            prop=whisky?Prop.Whisky:watch?Prop.Watch:Prop.Chips;
            time=ms;
            icon=shelfIcon;
            raycastTarget=false;
            SetVerticesDirty();
        }

        private float Ramp(float a,float b)=>Mathf.SmoothStep(0,1,(time-a)/(b-a));
        private static float Sq(float x)=>x*x;

        // Local x is mirrored on the right glass. The liquid counter-rotates.
        private static int Glass(float x,float y,float slope,float wave)
        {
            float a=Mathf.Abs(x);
            float edge=61-.085f*(y+60);
            if (y< -69 || y>69 || a>edge+3 || (y>62 && a>48)) return 0;
            if (y< -65 || y>64 || a>edge) return 1;
            if (y< -56 || a>edge-6 || y>55) return 2;
            if (y>48) return 9;
            for (int j=-1;j<=1;j+=2)
            {
                float dx=x-j*21-wave*4,dy=y+10-j*9-wave*j*5;
                float d=Mathf.Max(Mathf.Abs(dx+j*.32f*dy),Mathf.Abs(dy-j*.32f*dx));
                if (d<18) return d>12 || (dx< -4 && dy< -4)?2:9;
            }
            float level=y+16+x*slope-wave*8;
            if (a>edge-14 && x<0 && y<30) return 9;
            if (level<0) return x>40 && y< -27?15:5;
            return level<7?3:y>39?8:y>19?6:7;
        }

        private static int Watch(float x,float y,float wind,float vx,float vy)
        {
            float a=Mathf.Abs(x),r=x*x+y*y;
            if (y< -87)
            {
                if (y>=-109 && a<21) return Mathf.Repeat(x+wind*18,10)<5?4:3;
                float bow=x*x+Sq(y+112);
                return bow>Sq(25)||bow<Sq(15)?0:bow>Sq(22)?4:3;
            }
            if (r>Sq(84)) return x*x+Sq(y-5)<=Sq(88)?4:0;
            if (r>Sq(74)) return y< -31?2:3;
            if (r>Sq(68)) return 4;
            if (r<Sq(9)) return 3;
            float along=x*vx+y*vy;
            if (along>0 && along<56 && Mathf.Abs(x*vy-y*vx)<4) return 10;
            if (x<0 && x> -31 && Mathf.Abs(y-x)<6) return 2;
            if (r>Sq(54))
            {
                float b=Mathf.Abs(y);
                if (a<5 || b<5) return 2;
                if (Mathf.Abs(a-1.732f*b)<7 || Mathf.Abs(b-1.732f*a)<7) return 3;
            }
            return 1;
        }

        private static int Chip(float x,float y,bool blue,float shift)
        {
            float a=Mathf.Abs(x),r=x*x+Sq(y/.43f);
            int face=blue?13:11,side=blue?14:12;
            if (r>Sq(70))
            {
                float edge=x*x+Sq((y-14)/.43f);
                if (edge>Sq(70)) return 0;
                if (edge>Sq(65)) return 1;
                if (Mathf.Abs(a-39)<7 || a<6) return 9;
                return side;
            }
            if (r>Sq(64)) return 1;
            if (r>Sq(49) && (Mathf.Abs(x+shift)<10 || Mathf.Abs(a-45)<9 || Mathf.Abs(y)<6)) return 2;
            if (r>Sq(43) && r<Sq(50)) return side;
            return a+Mathf.Abs(y)*2.1f<28?2:face;
        }

        private void Strip(VertexHelper mesh,int index,float x,float y,float width)
        {
            int n=mesh.currentVertCount;
            var color=Palette[index];
            mesh.AddVert(new Vector2(x,-y),color,Vector2.zero);
            mesh.AddVert(new Vector2(x+width,-y),color,Vector2.zero);
            mesh.AddVert(new Vector2(x,-y-Cell),color,Vector2.zero);
            mesh.AddVert(new Vector2(x+width,-y-Cell),color,Vector2.zero);
            mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n+2,n+1,n+3);
        }

        private void Piece(VertexHelper mesh,float cx,float cy,float angle,int side,float phase,float hand)
        {
            float cos=Mathf.Cos(angle),sin=Mathf.Sin(angle);
            float vx=Mathf.Sin(hand),vy=-Mathf.Cos(hand);
            int extent=prop==Prop.Chips?75:prop==Prop.Whisky?90:145;
            int left=Cell*Mathf.FloorToInt((cx-extent)/Cell),right=left+2*extent;
            int top=Cell*Mathf.FloorToInt((cy-extent)/Cell);
            for (int y=top;y<top+2*extent;y+=Cell)
            {
                int start=left,ink=0;
                for (int x=left;x<=right;x+=Cell)
                {
                    float dx=x+2.5f-cx,dy=y+2.5f-cy;
                    float u=dx*cos+dy*sin,v=dy*cos-dx*sin;
                    int next=x==right?0:prop==Prop.Whisky?Glass(-side*u,v,-side*sin/cos,phase):
                        prop==Prop.Watch?Watch(u,v,phase,vx,vy):Chip(u,v,side>0,phase);
                    if (ink==next) continue;
                    if (ink!=0) Strip(mesh,ink,start,y,x-start);
                    start=x;ink=next;
                }
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (icon && prop==Prop.Whisky)
            {
                Piece(mesh,0,0,0,-1,0,0);
                return;
            }
            if (icon && prop==Prop.Chips)
            {
                for (int i=0;i<4;i++)
                    Piece(mesh,0,26-i*22,0,(i&1)==0?1:-1,0,0);
                return;
            }
            float drop=28*Ramp(prop==Prop.Whisky?720:prop==Prop.Watch?570:650,
                                prop==Prop.Whisky?850:prop==Prop.Watch?700:780);
            if (prop==Prop.Whisky)
            {
                float a=Ramp(0,322),back=Ramp(358,485),set=Ramp(440,700);
                float hit=Mathf.Max(0,time-340),u=Mathf.Clamp01(hit/190);
                float wave=Mathf.Sin(hit/32)*Mathf.Exp(-hit/150);
                for (int i=-1;i<=1;i+=2)
                    Piece(mesh,i*(236-165*a+45*back+47*set),43-62*Ramp(0,340)+55*set+drop,
                        -i*(.235f*a-.29f*back+.055f*set),i,wave,0);
                int length=Cell*Mathf.RoundToInt(4*u*(1-u)*4);
                if (length>0)
                {
                    Strip(mesh,2,-length,-110,2*length);
                    for (int y=-110-length;y<=-110+length;y+=Cell) Strip(mesh,3,-5,y,10);
                }
            }
            else if (prop==Prop.Watch)
            {
                float wind=Ramp(45,145)+Ramp(175,275)+Ramp(305,405);
                float tick=Ramp(85,160)+Ramp(215,290)+Ramp(345,420);
                float enter=1-Ramp(0,180);
                Piece(mesh,0,icon?20:20+22*enter+drop,icon?0:
                    -(13*enter+Mathf.Sin(2*Mathf.PI*wind)*2)*Mathf.Deg2Rad,0,wind,icon?Mathf.PI/3:tick*Mathf.PI/5);
            }
            else for (int i=0;i<8;i++)
            {
                int side=(i&1)==0?-1:1;
                float u=Ramp(24+42*i,266+42*i),hop=Mathf.Sin(Mathf.PI*u);
                Piece(mesh,side*(126*(1-u)+3*hop),46-15*(i/2)-15*((i+1)/2)*u-45*hop+drop,
                    0,side,side*14*hop,0);
            }
        }
    }
}
