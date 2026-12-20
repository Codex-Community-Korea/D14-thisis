using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // Corresponding landmarks on front, lowered and turned portraits.
    // All layers use exactly the same output vertices, including the collar edge.
    public sealed class GuestFocus : RawImage
    {
        private static readonly int[] X={0,255,368,405,445,480,504,555,600,620,642,695,745,766,810,940,1000,1254};
        private static readonly int[] Y={0,18,140,250,285,300,313,316,340,355,371,400,450,465,545,620,725,822,945,1040,1130,1190,1243,1254};
        private static readonly int[][] Nod={
            new[]{0,98,272,416,472,500,519,522,554,570,583,618,656,672,742,790,858,918,1010,1080,1145,1198,1243,1254},
            new[]{0,121,300,451,491,505,519,522,548,557,567,601,623,632,670,710,755,822},
            new[]{0,18,140,250,277,299,317,320,340,355,371,400,450,465,545,620}
        };
        private static readonly int[][] Turn={
            new[]{0,210,336,373,414,431,440,466,474,480,502,552,600,630,740,918,1000,1254},
            new[]{0,255,390,446,506,551,574,658,722,758,766,782,801,816,846,951,1000,1254},
            new[]{0,206,328,363,401,415,429,448,455,461,485,550,605,655,743,917,1000,1254}
        };
        private int id, layer;
        private Vector3 pose, rest;

        internal static GuestFocus Create(RectTransform parent,int layer)
        {
            var rt=new GameObject("Gaze "+layer,typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent,false);
            rt.anchorMin=Vector2.zero;
            rt.anchorMax=Vector2.one;
            rt.offsetMin=rt.offsetMax=Vector2.zero;
            var part=rt.gameObject.AddComponent<GuestFocus>();
            part.raycastTarget=false;
            part.layer=layer;
            part.enabled=false;
            return part;
        }

        internal void Sample(int stage,Texture source,Vector3 shape,Vector3 pigment,Vector3 idle)
        {
            enabled=pigment[layer]>0;
            if (!enabled) return;
            id=stage;
            texture=source;
            pose=shape;
            rest=idle;
            // Source-over normalization keeps the face solid. Fade the last
            // sliver of the lower silhouette instead of cutting it off.
            float sum=layer==0?pigment.x:layer==1?pigment.x+pigment.y:1;
            color=new Color(1,1,1,pigment[layer]/Mathf.Max(.24f,sum));
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            float end=id==0?1040:id==1?822:620;
            for (int j=0;j<Nod[id].Length;j++)
            for (int i=0;i<X.Length;i++)
            {
                int x=X[i], y=Y[j];
                float mid=Mathf.Clamp01((x-255)/190f)*Mathf.Clamp01((1000-x)/190f);
                float head=Mathf.Clamp01((end-y)/(end-465));
                float turn=head*(.24f+.76f*Mathf.Clamp01((y-60)/225f));
                float face=Mathf.Clamp01((x-368)/112f)*Mathf.Clamp01((890-x)/124f);
                float down=(Nod[id][j]-y)*Mathf.Lerp(mid,face,(y-285)/175f);
                float spread=(x-625)*mid*(id==0?.16f:id==1?-.14f:0)*
                    (id==0?Mathf.Clamp01((1130-y)/210f):Mathf.Clamp01((725-y)/225f))*Mathf.Clamp01(y/180f);
                float side=(Turn[id][i]-x)*turn;
                float tilt=(id==0?-22:id==1?-6:7)*mid*head*Mathf.Clamp01(y/300f);
                float u=x+(layer==1?spread:layer==2?side:0);
                float v=y+(layer==1?down:layer==2?tilt:0);
                float px=x+pose.y*spread+pose.z*side;
                float py=y+pose.y*down+pose.z*tilt+pose.x*GuestIdle.Offset(id,rest,x,y);
                int n=mesh.currentVertCount;
                mesh.AddVert(new Vector3(r.xMin+px*r.width/1254,r.yMax-py*r.height/1254),
                    color,new Vector2(u/1254,1-v/1254));
                if (i==0 || j==0) continue;
                int a=n-X.Length-1;
                mesh.AddTriangle(a,a+1,n-1);
                mesh.AddTriangle(n-1,a+1,n);
            }
        }
    }
}
