using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace SonicXInfinite.Menu {
[RequireComponent(typeof(CanvasRenderer))]
public sealed class NeonMenuButton : MaskableGraphic, ISelectHandler, IDeselectHandler, IPointerEnterHandler {
 public bool selected; public float glow; public Button button;
 public void OnSelect(BaseEventData e){selected=true;}
 public void OnDeselect(BaseEventData e){selected=false;}
 public void OnPointerEnter(PointerEventData e){if(button&&button.interactable)button.Select();}
 void Update(){float target=selected&&button&&button.interactable?1:0;float n=Mathf.MoveTowards(glow,target,Time.unscaledDeltaTime*5);if(n!=glow||glow>0){glow=n;SetVerticesDirty();}}
 void Polygon(VertexHelper vh,Rect r,Color c,float cut){int k=vh.currentVertCount;var p=new[]{new Vector2(r.xMin+cut,r.yMin),new Vector2(r.xMax-cut,r.yMin),new Vector2(r.xMax,r.yMin+cut),new Vector2(r.xMax,r.yMax-cut),new Vector2(r.xMax-cut,r.yMax),new Vector2(r.xMin+cut,r.yMax),new Vector2(r.xMin,r.yMax-cut),new Vector2(r.xMin,r.yMin+cut)};foreach(var v in p)vh.AddVert(v,c,Vector2.zero);for(int i=1;i<7;i++)vh.AddTriangle(k,k+i,k+i+1);}
 protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();var r=rectTransform.rect;var tint=Color.Lerp(new Color(.8f,.02f,.18f),new Color(.02f,.65f,1),glow);float enabledAlpha=button&&!button.interactable?.28f:1;
 for(int i=5;i>0;i--){var outer=r;outer.xMin-=i*2;outer.xMax+=i*2;outer.yMin-=i;outer.yMax+=i;var col=tint;col.a=.025f*enabledAlpha*(1+glow);Polygon(vh,outer,col,14);}
 tint.a=enabledAlpha;Polygon(vh,r,tint,12);r.xMin+=2;r.xMax-=2;r.yMin+=2;r.yMax-=2;Polygon(vh,r,Color.Lerp(new Color(.012f,.014f,.035f,.96f),new Color(.012f,.06f,.17f,.96f),glow),11);
 if(glow>.01f){var bar=r;bar.xMin=r.xMin+Mathf.Repeat(Time.unscaledTime*.35f,1)*r.width;bar.xMax=Mathf.Min(bar.xMin+80,r.xMax);bar.yMin=bar.yMax-2;var col=new Color(.5f,.9f,1,glow*.8f);Polygon(vh,bar,col,0);}
 }
}
}
