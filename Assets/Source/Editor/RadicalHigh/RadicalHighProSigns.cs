using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using TMPro;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighProSigns
{
 static RadicalHighProSigns(){EditorApplication.delayCall+=Run;}
 static bool UsesAtlas(MeshFilter f)=>f.GetComponent<Renderer>()&&f.GetComponent<Renderer>().enabled&&f.GetComponent<Renderer>().sharedMaterials.Any(m=>m&&m.HasProperty("_BaseColorMap")&&m.GetTexture("_BaseColorMap")&&m.GetTexture("_BaseColorMap").name.Contains("Background_Night_Buildings"));
 static void Run(){var folder=RadicalHighProAudit.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"/signs.request"))return;File.Delete(folder+"/signs.request");try{
 if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="radicalHigh")EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/radicalHigh.unity");
 var old=GameObject.Find("RadicalHigh Sharp Signs");if(old)Object.DestroyImmediate(old);var parent=new GameObject("RadicalHigh Sharp Signs");var mat=new Material(Shader.Find("HDRP/Lit")){name="Pro Sharp Sign Backplate",enableInstancing=true};mat.SetColor("_BaseColor",new Color(.015f,.018f,.04f));mat.SetFloat("_Smoothness",.3f);HDMaterial.ValidateMaterial(mat);const string path="Assets/Source/Materials/Stages/RadicalHigh/Pro_SignBackplate.mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing){Object.DestroyImmediate(mat);mat=existing;}else AssetDatabase.CreateAsset(mat,path);
 var log="Source atlas 2048x2048: logos occupy only a small number of source texels. Crisp vector mesh labels cover those source patches, preserving original textures, UVs and building geometry.\n";int count=0;var seen=new System.Collections.Generic.HashSet<string>();
 var readable=new System.Collections.Generic.List<ModelImporter>();foreach(var modelPath in Object.FindObjectsByType<MeshFilter>().Where(UsesAtlas).Select(f=>AssetDatabase.GetAssetPath(f.sharedMesh)).Distinct()){var importer=AssetImporter.GetAtPath(modelPath) as ModelImporter;if(importer&&!importer.isReadable){importer.isReadable=true;importer.SaveAndReimport();readable.Add(importer);}}
 var regions=new[]{new Rect(.9185f,.5908f,.0137f,.044f),new Rect(.857f,.056f,.014f,.05f)};
 foreach(var f in Object.FindObjectsByType<MeshFilter>().Where(UsesAtlas)){var mesh=f.sharedMesh;if(!mesh.isReadable)continue;var uv=mesh.uv;var vertices=mesh.vertices;var triangles=mesh.triangles;if(uv.Length!=vertices.Length)continue;
 if(seen.Add(mesh.name))log+="MESH "+mesh.name+" uv="+uv.Min(u=>u.x)+","+uv.Max(u=>u.x)+" / "+uv.Min(u=>u.y)+","+uv.Max(u=>u.y)+"\n";foreach(var region in regions){var at=region.center;for(int i=0;i<triangles.Length;i+=3){int ia=triangles[i],ib=triangles[i+1],ic=triangles[i+2];var a=uv[ia];var u=uv[ib]-a;var v=uv[ic]-a;float determinant=u.x*v.y-u.y*v.x;if(Mathf.Abs(determinant)<1e-8f)continue;
 Vector2 Bary(Vector2 q){q-=a;return new Vector2((q.x*v.y-q.y*v.x)/determinant,(u.x*q.y-u.y*q.x)/determinant);}
 var bc=Bary(at);if(bc.x<0||bc.y<0||bc.x+bc.y>1)continue;
 Vector3 Map(Vector2 q){var b=Bary(q);return f.transform.TransformPoint(vertices[ia]+(vertices[ib]-vertices[ia])*b.x+(vertices[ic]-vertices[ia])*b.y);}
 var center=Map(at);var normal=Vector3.Cross(f.transform.TransformVector(vertices[ib]-vertices[ia]),f.transform.TransformVector(vertices[ic]-vertices[ia])).normalized;if(Mathf.Abs(Vector3.Dot(normal,Vector3.up))>.25f)break;
 if(Vector3.Dot(normal,center-f.GetComponent<Renderer>().bounds.center)<0)normal=-normal;var right=Vector3.Cross(Vector3.up,normal).normalized;var up=Vector3.Cross(normal,right).normalized;var points=new[]{Map(region.min),Map(region.max),Map(new Vector2(region.xMin,region.yMax)),Map(new Vector2(region.xMax,region.yMin))};float width=points.Max(p=>Vector3.Dot(p-center,right))-points.Min(p=>Vector3.Dot(p-center,right));float height=points.Max(p=>Vector3.Dot(p-center,up))-points.Min(p=>Vector3.Dot(p-center,up));log+="HIT "+mesh.name+" region="+region+" width="+width+" height="+height+" normal="+normal+"\n";if(width<.3f||height<.2f||width>50||height>25)break;
 var panel=GameObject.CreatePrimitive(PrimitiveType.Cube);panel.name="Letrero nitido NEXO "+count;panel.transform.SetParent(parent.transform);panel.transform.SetPositionAndRotation(center+normal*.07f,Quaternion.LookRotation(normal,up));panel.transform.localScale=new Vector3(width*1.05f,height*1.05f,.045f);panel.GetComponent<Renderer>().sharedMaterial=mat;panel.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;Object.DestroyImmediate(panel.GetComponent<Collider>());
 var g=new GameObject("Texto vectorial frontal");g.transform.SetParent(parent.transform);g.transform.SetPositionAndRotation(center+normal*.105f,Quaternion.LookRotation(-normal,up));var t=g.AddComponent<TextMeshPro>();t.font=TMP_Settings.defaultFontAsset;t.text="NEXO";t.alignment=TextAlignmentOptions.Center;t.color=new Color(.15f,.85f,1);t.rectTransform.sizeDelta=new Vector2(width*.9f,height*.9f);t.enableAutoSizing=true;t.fontSizeMin=1;t.fontSizeMax=60;t.enableWordWrapping=false;t.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;log+="SIGN "+f.name+" width="+width+" height="+height+" world="+center+" normal="+normal+"\n";count++;break;
 }} }
 foreach(var importer in readable){importer.isReadable=false;importer.SaveAndReimport();}
 File.WriteAllText(folder+"/signs.txt",log+"Total crisp vector replacements="+count+"\n");AssetDatabase.SaveAssets();var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 }catch(Exception e){File.WriteAllText(folder+"/signs-error.txt",e.ToString());Debug.LogException(e);}}
}
