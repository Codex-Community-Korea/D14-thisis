using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // A portrait is drawn as disjoint head, body and moving sleeve regions.
    // Only the clipped card is overlaid. Textures need no CPU read access.
    public sealed class GuestPart : RawImage
    {
        internal enum Part { Face, Body, Arm, Card }
        private Part part;
        private GuestMotion.Pose pose;
        private float time;
        private Rect bounds;
        private const int Size=GuestMotion.Size;
        // Widen only the visible card between Baek's fingers. Keep the same UVs and hand path.
        private static readonly int[] HideCorner = {683,1160,698,1152,727,1152,717,1175,730,1192,683,1192};
        private static readonly int[] SwapCorner = {716,1213,758,1158,761,1214};

        internal static GuestPart Create(RectTransform parent,Part part)
        {
            var area=new GameObject(part.ToString(),typeof(RectTransform)).GetComponent<RectTransform>();
            area.SetParent(parent,false);
            area.anchorMin=Vector2.zero;
            area.anchorMax=Vector2.one;
            area.offsetMin=area.offsetMax=Vector2.zero;
            var layer=area.gameObject.AddComponent<GuestPart>();
            layer.part=part;
            layer.raycastTarget=false;
            layer.enabled=false;
            return layer;
        }

        internal void Show(Texture source, GuestMotion.Pose sample, float ms)
        {
            enabled=source!=null;
            if (!enabled) return;
            if (texture==source && pose.Id==sample.Id && time==ms) return;
            texture=source;
            pose=sample;
            time=ms;
            SetVerticesDirty();
        }

        private void Point(VertexHelper mesh,int x,int y,float dx=0,float dy=0)
        {
            var position=new Vector3(bounds.xMin+bounds.width*(x+dx)/Size,
                                     bounds.yMax-bounds.height*(y+dy)/Size);
            mesh.AddVert(position,color,new Vector2(x/(float)Size,1-y/(float)Size));
        }

        private void Piece(VertexHelper mesh,int l,int top,int r,int bottom)
        {
            int n=mesh.currentVertCount;
            Point(mesh,l,top); Point(mesh,r,top); Point(mesh,l,bottom); Point(mesh,r,bottom);
            mesh.AddTriangle(n,n+1,n+2); mesh.AddTriangle(n+2,n+1,n+3);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            bounds=rectTransform.rect;
            int cut=pose.Noh?860:822, width=pose.Noh?625:605;
            // Doka lowers his chin into the collar in Alert. Keep the full
            // collar with his face, down to the first fixed row of the arm.
            int neckline=pose.Noh?620:cut;
            if (part==Part.Face) { Piece(mesh,0,0,Size,neckline); return; }
            if (part==Part.Body)
            {
                if (neckline<cut) Piece(mesh,0,neckline,Size,cut);
                if (time<0) Piece(mesh,0,cut,Size,Size);
                else Piece(mesh,pose.Left?width:0,cut,pose.Left?Size:Size-width,Size);
                return;
            }
            if (part==Part.Card)
            {
                pose.Corner(out float dx,out float dy);
                var uv=GuestMotion.Corners[pose.Id];
                var xy=pose.Id==1 ? SwapCorner : pose.Id==4 ? HideCorner : uv;
                for (int i=0;i<uv.Length;i+=2)
                    Point(mesh,uv[i],uv[i+1],dx+xy[i]-uv[i],dy+xy[i+1]-uv[i+1]);
                var indices=GuestMotion.Triangles[pose.Id];
                for (int i=0;i<indices.Length;i+=3) mesh.AddTriangle(indices[i],indices[i+1],indices[i+2]);
                return;
            }
            var xs=pose.Noh?GuestMotion.NohX:GuestMotion.DokaX;
            var ys=pose.Noh?GuestMotion.NohY:GuestMotion.DokaY;
            foreach (int y in ys)
            for (int col=0;col<xs.Length;col++)
            {
                int x=xs[col], n=mesh.currentVertCount;
                float dx,dy;
                pose.Arm(x,y,out dx,out dy);
                Point(mesh,pose.Left?x:Size-x,y,dx,dy);
                if (col==0 || y==ys[0]) continue;
                int a=n-xs.Length-1, b=a+1, c=n-1;
                if (pose.Left) { mesh.AddTriangle(a,b,c); mesh.AddTriangle(c,b,n); }
                else { mesh.AddTriangle(a,c,b); mesh.AddTriangle(c,n,b); }
            }
        }
    }
}
