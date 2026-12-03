using UnityEngine;
namespace SonicXInfinite.Integracion
{
    // Recovered m06_ds_arrow_a_sy1.uv-anim: 30 FPS, keys 0/20/40/60, offsets 0/.17/.34/.34.
    public sealed class RadicalArrowUvAnimation : MonoBehaviour
    {
        public Renderer[] targets=System.Array.Empty<Renderer>();
        MaterialPropertyBlock block;
        void Awake(){block=new MaterialPropertyBlock();}
        static readonly int Map=Shader.PropertyToID("_EmissiveColorMap_ST");
        public float Offset {get;private set;}
        void Update()
        {
            float frame=Mathf.Repeat(Time.time*30,60);
            Offset=frame<20?Mathf.Lerp(0,.17f,frame/20):frame<40?Mathf.Lerp(.17f,.34f,(frame-20)/20):.34f;
            foreach(var renderer in targets)
            {
                if(!renderer)continue;
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    if(!materials[i]||!materials[i].name.Contains("arrow_a_sy1"))continue;
                    renderer.GetPropertyBlock(block,i);block.SetVector(Map,new Vector4(1,1,Offset,0));renderer.SetPropertyBlock(block,i);
                }
            }
        }
    }
}

