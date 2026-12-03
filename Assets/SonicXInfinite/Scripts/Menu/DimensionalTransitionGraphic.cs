using UnityEngine;using UnityEngine.UI;
namespace SonicXInfinite.Menu {
[RequireComponent(typeof(CanvasRenderer))]
public sealed class DimensionalTransitionGraphic:MaskableGraphic {
 public CanvasGroup group;
 void Update(){if(group&&group.alpha>.001f)SetVerticesDirty();}
 void Quad(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color col){int n=vh.currentVertCount;vh.AddVert(a,col,Vector2.zero);vh.AddVert(b,col,Vector2.zero);vh.AddVert(c,col,Vector2.zero);vh.AddVert(d,col,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);}
 void Edge(VertexHelper vh,Vector2 a,Vector2 b,Color c){var d=(b-a).normalized;var p=new Vector2(-d.y,d.x)*2;Quad(vh,a+p,b+p,b-p,a-p,c);}
 protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();var r=rectTransform.rect;float time=Time.unscaledTime;
 for(int i=0;i<18;i++){float side=i%2==0?-1:1;float drift=Mathf.Repeat(time*.65f+i*.137f,1);float x=r.center.x+side*r.width*(.56f-drift*.23f);float y=r.yMin+Mathf.Repeat(i*.193f+time*.1f,1)*r.height;float s=25+i%4*12;var c=i%3==0?new Color(.04f,.6f,1,.8f):new Color(1,.015f,.32f,.8f);var a=new Vector2(x,y+s);var b=new Vector2(x+s,y);var cc=new Vector2(x,y-s);var d=new Vector2(x-s,y);Edge(vh,a,b,c);Edge(vh,b,cc,c);Edge(vh,cc,d,c);Edge(vh,d,a,c);}
 for(int i=0;i<9;i++){float y=r.yMin+Mathf.Repeat(i*.171f+time*.35f,1)*r.height;float w=r.width*(.06f+.04f*(i%3));float x=i%2==0?r.xMin:r.xMax-w;Quad(vh,new Vector2(x,y),new Vector2(x+w,y),new Vector2(x+w,y+2),new Vector2(x,y+2),new Color(1,.01f,.25f,.5f));}
 }
}
}
