using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // The original glass and chips are part of the 1664 x 936 room texture.
    // Sample just their silhouettes so the wood behind them never scales.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ShelfCutout : MaskableGraphic
    {
        private Texture2D room;
        private bool glass;
        private Vector2 Origin => glass ? new Vector2(1633.5f,359) : new Vector2(1552.5f,358);
        public override Texture mainTexture => room ? room : base.mainTexture;

        internal void SetSource(bool whisky, Texture2D texture)
        {
            glass = whisky;
            room = texture;
            raycastTarget = false;
            SetAllDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            void Band(float left, float top, float right, float bottom)
            {
                float pad = room ? 0 : 2;
                int first = mesh.currentVertCount;
                void Corner(float x,float y)
                {
                    var uv = new Vector2(x/1664,1-y/936);
                    var pos = new Vector2(x-Origin.x,Origin.y-y);
                    mesh.AddVert(pos,color,uv);
                }
                Corner(left-pad,top-pad);
                Corner(right+pad,top-pad);
                Corner(right+pad,bottom+pad);
                Corner(left-pad,bottom+pad);
                mesh.AddTriangle(first,first+1,first+2);
                mesh.AddTriangle(first,first+2,first+3);
            }
            if (glass)
            {
                Band(1615,329,1652,331);
                Band(1612,331,1655,333);
                Band(1610,333,1657,356);
                Band(1611,356,1656,383);
                Band(1613,383,1654,386);
                Band(1616,386,1651,388);
                Band(1622,388,1646,389);
            }
            else
            {
                Band(1511,330,1541,332);
                Band(1507,332,1543,334);
                Band(1548,332,1568,334);
                Band(1506,334,1571,337);
                Band(1506,337,1573,346);
                Band(1506,346,1597,348);
                Band(1506,348,1599,378);
                Band(1510,378,1599,380);
                Band(1546,380,1599,382);
                Band(1561,382,1598,384);
                Band(1564,384,1595,386);
            }
        }
    }
}
