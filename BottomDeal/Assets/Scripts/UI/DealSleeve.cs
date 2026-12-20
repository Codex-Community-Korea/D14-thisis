using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // A sleeve on either side of the table. Keep the thumb, cuff and gold buttons at
    // native scale. Only the fabric below source row 1100 gains length.
    public sealed class DealSleeve : RawImage
    {
        private float extension;
        private const float Split=1100f/1536f;

        internal void Reach(Vector2 nail,float degrees)
        {
            var rt=rectTransform;
            rt.anchoredPosition=nail;
            rt.localRotation=Quaternion.Euler(0,0,degrees);
            float angle=degrees*Mathf.Deg2Rad;
            float sine=Mathf.Sin(angle),cosine=Mathf.Cos(angle);
            // Project the raised outer edge past the actual bottom of the felt.
            float outer=sine<0 ? rt.rect.xMin : rt.rect.xMax;
            float depth=(1090+nail.y+outer*sine)/cosine;
            float extra=Mathf.Max(0,depth+rt.rect.yMin);
            if (extra==extension) return;
            extension=extra;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            float seam=r.yMax-r.height*Split;
            Piece(mesh,r,seam+1,r.yMin-extension,1-Split,0);
            Piece(mesh,r,r.yMax,seam,1,1-Split);
        }

        private void Piece(VertexHelper mesh,Rect r,float top,float bottom,float a,float b)
        {
            int n=mesh.currentVertCount;
            mesh.AddVert(new Vector3(r.xMin,top),color,new Vector2(uvRect.xMin,a));
            mesh.AddVert(new Vector3(r.xMax,top),color,new Vector2(uvRect.xMax,a));
            mesh.AddVert(new Vector3(r.xMin,bottom),color,new Vector2(uvRect.xMin,b));
            mesh.AddVert(new Vector3(r.xMax,bottom),color,new Vector2(uvRect.xMax,b));
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n+2,n+1,n+3);
        }
    }
}
