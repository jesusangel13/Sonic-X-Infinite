using System; using System.IO; using System.Linq; using UnityEditor; using UnityEngine;
[InitializeOnLoad] public static class MenuSonicExport {
 const string D="Backups/SonicXInfiniteMenu_20261031";
 [Serializable] class Data { public Part[] parts;public float duration;public int frames; }
 [Serializable] class Frame {public Vector3[] vertices;}
 [Serializable] class Part {public string name;public int[] triangles;public Vector2[] uv;public Frame[] frames;public string texture;public Color color;}
 static MenuSonicExport(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(D+"/export.request"))return;File.Delete(D+"/export.request");try{Export();}catch(Exception e){File.WriteAllText(D+"/export.done",e.ToString());}}
 static void Export(){
 var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Models/UnleashedSonic/UnleashedSonic.fbx");
 var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Source/Models/UnleashedSonic/Animations/sonic_run.anim");
 var go=UnityEngine.Object.Instantiate(model);go.hideFlags=HideFlags.HideAndDontSave;var renderers=go.GetComponentsInChildren<SkinnedMeshRenderer>();var parts=new System.Collections.Generic.List<Part>();int n=24;
 foreach(var r in renderers){for(int sub=0;sub<r.sharedMesh.subMeshCount;sub++){
 var m=r.sharedMaterials[Mathf.Min(sub,r.sharedMaterials.Length-1)];Texture tex=m.HasProperty("_BaseColorMap")?m.GetTexture("_BaseColorMap"):m.mainTexture;
 var p=new Part{name=r.name+"_"+sub,triangles=r.sharedMesh.GetTriangles(sub),uv=r.sharedMesh.uv,frames=new Frame[n+1],texture=AssetDatabase.GetAssetPath(tex),color=m.HasProperty("_BaseColor")?m.GetColor("_BaseColor"):Color.white};
 var mesh=new Mesh();for(int f=0;f<=n;f++){clip.SampleAnimation(go,(f==n?0:f/(float)n)*clip.length);r.BakeMesh(mesh);p.frames[f]=new Frame{vertices=mesh.vertices.Select(v=>go.transform.InverseTransformPoint(r.transform.TransformPoint(v))).ToArray()};}UnityEngine.Object.DestroyImmediate(mesh);parts.Add(p);
 }} File.WriteAllText(D+"/sonic-mesh-animation.json",JsonUtility.ToJson(new Data{parts=parts.ToArray(),duration=clip.length,frames=n}));UnityEngine.Object.DestroyImmediate(go);File.WriteAllText(D+"/export.done","OK parts="+parts.Count+" length="+clip.length);
 }
}

