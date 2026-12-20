using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // Used only on the full resting portrait or the two stationary guest layers.
    // Source rows and columns are identical on the two sides of the collar seam.
    public sealed class GuestIdle : BaseMeshEffect
    {
        private static readonly int[] X = {0,115,255,368,405,445,480,504,600,620,642,745,766,940,1000,1139,1254};
        private static readonly int[] Y = {0,285,313,316,355,371,400,465,620,725,822,945,1040,1130,1190,1243,1254};
        private int stage, top, bottom, frame=-1;

        private float weight=1;
        private bool hidden;

        internal void Blend(float strength,bool suppress=false)
        {
            if (weight==strength && suppress==hidden) return;
            weight=strength;
            hidden=suppress;
            graphic.SetVerticesDirty();
        }

        internal void Sample(int id,int first,int last,int tick)
        {
            if (stage==id && frame==tick && first==top && last==bottom) return;
            stage=id; top=first; bottom=last; frame=tick;
            graphic.SetVerticesDirty();
        }

        private static float Ramp(float ms,float start,float length)
            => Mathf.SmoothStep(0,1,(ms-start)/length);

        internal static Vector3 Channels(int stage,int frame)
        {
            if (frame<0) return Vector3.zero;
            int period=stage==0?3720:stage==1?4580:5330;
            int ms=(frame*20)%period;
            float lift=(stage==0?7:stage==1?5:4)*(.5f-.5f*Mathf.Cos(2*Mathf.PI*ms/period));
            float b=ms-(stage==0?1140:1810);
            float blink=stage==2?0:Ramp(b,0,60)-Ramp(b,85,100);
            float k=ms-period*.72f;
            float tap=(stage==0?9:stage==1?7:5)*(Ramp(k,0,115)-Ramp(k,115,100));
            return new Vector3(lift,blink,tap);
        }

        internal static float Offset(int stage,Vector3 rest,int x,int y)
        {
            float lift=rest.x,blink=rest.y,tap=rest.z;
            float dy=0;
            if (y>=465 && y<=1040)
            {
                float chest=Mathf.Clamp01((y-465)/260f)*Mathf.Clamp01((1040-y)/235f);
                dy=-lift*chest*Mathf.Clamp01(Mathf.Min(x,1254-x)/255f);
            }
            else if (y>=1130)
            {
                float finger=Mathf.Clamp01((x-368)/37f)*Mathf.Clamp01((480-x)/35f);
                dy=-tap*finger*Mathf.Clamp01((y-1130)/60f)*Mathf.Clamp01((1254-y)/11f);
            }
            else if (blink>0)
            {
                int upper=stage==0?313:316, lower=stage==0?371:355;
                float eye=Mathf.Clamp01((x-480)/24f)*Mathf.Clamp01((766-x)/21f)
                    *Mathf.Clamp01(Mathf.Abs(x-620)/20f);
                if (y>=upper && y<=lower)
                {
                    float lid=upper+2+5f*(y-upper)/(lower-upper);
                    dy=blink*eye*(lid-y);
                }
            }
            return dy;
        }

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive()) return;
            if (hidden) { mesh.Clear(); return; }
            if (frame<0) return;
            Vector3 rest=Channels(stage,frame)*weight;
            var rect=graphic.rectTransform.rect;
            mesh.Clear();
            foreach (int y in Y)
            {
                if (y<top || y>bottom) continue;
                for (int i=0;i<X.Length;i++)
                {
                    int x=X[i],n=mesh.currentVertCount;
                    float dy=Offset(stage,rest,x,y);
                    var v=new Vector3(rect.xMin+x*rect.width/1254,rect.yMax-(y+dy)*rect.height/1254);
                    mesh.AddVert(v,graphic.color,new Vector2(x/1254f,1-y/1254f));
                    if (i==0 || y==top) continue;
                    int a=n-X.Length-1;
                    mesh.AddTriangle(a,a+1,n-1); mesh.AddTriangle(n-1,a+1,n);
                }
            }
        }
    }
}
