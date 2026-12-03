using UnityEngine;

namespace SonicXInfinite.Integracion
{
 // Existing lava texture/material, animated per renderer without runtime material clones.
 [RequireComponent(typeof(Renderer))]
 public sealed class LavaSurfaceMotion:MonoBehaviour
 {
  public Vector2 flow=new Vector2(.018f,.009f);public float pulse=.15f;
  Renderer surface;MaterialPropertyBlock block;Vector4[] tiling;Color[] emission;
  void Awake(){surface=GetComponent<Renderer>();block=new MaterialPropertyBlock();var materials=surface.sharedMaterials;tiling=new Vector4[materials.Length];emission=new Color[materials.Length];
   for(int i=0;i<materials.Length;i++){var m=materials[i];var scale=m&&m.HasProperty("_BaseColorMap")?m.GetTextureScale("_BaseColorMap"):Vector2.one;var offset=m&&m.HasProperty("_BaseColorMap")?m.GetTextureOffset("_BaseColorMap"):Vector2.zero;tiling[i]=new Vector4(scale.x,scale.y,offset.x,offset.y);emission[i]=m&&m.HasProperty("_EmissiveColor")?m.GetColor("_EmissiveColor"):Color.black;}}
  void Update(){for(int i=0;i<tiling.Length;i++){surface.GetPropertyBlock(block,i);var st=tiling[i];st.z+=Mathf.Repeat(Time.time*flow.x,1);st.w+=Mathf.Repeat(Time.time*flow.y,1);block.SetVector("_BaseColorMap_ST",st);if(surface.sharedMaterials[i]&&surface.sharedMaterials[i].HasProperty("_Offset"))block.SetVector("_Offset",new Vector4(flow.x,flow.y,0,0));if(surface.sharedMaterials[i]&&surface.sharedMaterials[i].HasProperty("_ColorMultiply"))block.SetFloat("_ColorMultiply",1.8f+pulse*Mathf.Sin(Time.time*1.7f));block.SetColor("_EmissiveColor",emission[i]*(1+pulse*Mathf.Sin(Time.time*1.7f)));surface.SetPropertyBlock(block,i);}}
  void OnDisable(){if(surface)for(int i=0;i<tiling.Length;i++)surface.SetPropertyBlock(null,i);}
 }
}
