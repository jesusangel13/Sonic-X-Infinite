using UnityEngine;
using UnityEngine.UI;

namespace SurgeEngine.RadicalCover
{
    // One UI mesh, no textures, particles, allocations or input targets per frame.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RadicalCoverFrame : MaskableGraphic
    {
        float started;
        readonly Color cyan = new Color(.03f,.72f,1f);
        readonly Color red = new Color(1f,.12f,.24f);
        readonly Color magenta = new Color(.9f,.08f,.75f);
        protected override void OnEnable() { base.OnEnable(); started = Time.unscaledTime; raycastTarget = false; }
        void Update() { SetVerticesDirty(); }
        void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color c)
        {
            Vector2 n = new Vector2(-(b-a).y,(b-a).x).normalized * width*.5f;
            int i=vh.currentVertCount;
            vh.AddVert(a-n,c,Vector2.zero); vh.AddVert(a+n,c,Vector2.zero);
            vh.AddVert(b+n,c,Vector2.zero); vh.AddVert(b-n,c,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2); vh.AddTriangle(i,i+2,i+3);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); var r=rectTransform.rect; float t=Time.unscaledTime-started;
            var a=new Vector2(r.xMin,r.yMin); var b=new Vector2(r.xMin,r.yMax);
            var c=new Vector2(r.xMax,r.yMax); var d=new Vector2(r.xMax,r.yMin);
            Edge(vh,a,b,cyan); Edge(vh,b,c,cyan); Edge(vh,c,d,red); Edge(vh,d,a,magenta);
            // Precise luminous corner brackets, kept outside the artwork.
            Corner(vh,a,1,1);Corner(vh,b,1,-1);Corner(vh,c,-1,-1);Corner(vh,d,-1,1);
            float per=2*(r.width+r.height), travel=Mathf.Repeat(t*110,per);
            for(int k=0;k<12;k++)
            {
                float s=Mathf.Repeat(travel-k*5,per);
                Vector2 p=Point(s,r), q=Point(Mathf.Repeat(s+4,per),r);
                if((q-p).sqrMagnitude<100) Line(vh,p,q,4,new Color(.7f,.93f,1f,(1-k/12f)*.85f));
            }
            for(int k=0;k<22;k++)
            {
                float phase=Mathf.Repeat(k*.618034f+t*.023f,1);
                float x=Mathf.Lerp(r.xMin,r.xMax,phase);
                float y=(k%2==0?r.yMax+19:r.yMin-18)+Mathf.Sin(t*.7f+k*3.1f)*7;
                Color col=k%3==0?red:cyan; col.a=.25f+.35f*(.5f+.5f*Mathf.Sin(t*1.2f+k));
                float size=k%4==0?2.7f:1.4f;
                Line(vh,new Vector2(x-size,y),new Vector2(x+size,y),size,col);
            }
        }
        void Corner(VertexHelper vh,Vector2 p,float sx,float sy)
        {
            Color col=sx>0?cyan:red;
            Line(vh,p+new Vector2(-sx*7,sy*30),p+new Vector2(-sx*7,-sy*7),3,col);
            Line(vh,p+new Vector2(-sx*7,-sy*7),p+new Vector2(sx*48,-sy*7),3,col);
        }
        Vector2 Point(float s,Rect r)
        {
            if(s<r.width)return new Vector2(r.xMin+s,r.yMax); s-=r.width;
            if(s<r.height)return new Vector2(r.xMax,r.yMax-s); s-=r.height;
            if(s<r.width)return new Vector2(r.xMax-s,r.yMin); s-=r.width;
            return new Vector2(r.xMin,r.yMin+s);
        }
        void Edge(VertexHelper vh,Vector2 a,Vector2 b,Color c)
        {
            for(int k=6;k>=1;k--) { var glow=c; glow.a=.018f; Line(vh,a,b,k*5,glow); }
            var inner=c; inner.a=.8f; Line(vh,a,b,2,inner);
            Line(vh,a,b,.6f,new Color(.8f,.9f,1,.8f));
        }
    }
}
