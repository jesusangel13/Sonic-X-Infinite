using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEngine.UI;
[InitializeOnLoad] public static class MenuRuntimeDiagnostic {
 static MenuRuntimeDiagnostic(){EditorApplication.update+=Tick;}
 static void Tick(){const string d="Backups/SonicXInfiniteMenu_20261031";if(!Application.isPlaying||!File.Exists(d+"/diagnostic.request"))return;File.Delete(d+"/diagnostic.request");var s="";
 foreach(var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))s+="CAM "+c.name+" pos="+c.transform.position+" forward="+c.transform.forward+" culling="+c.cullingMask+" near="+c.nearClipPlane+" far="+c.farClipPlane+" enabled="+c.enabled+" target="+c.targetTexture+"\n";
 foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Take(15))s+="RENDER "+r.name+" bounds="+r.bounds+" mats="+string.Join(",",r.sharedMaterials.Select(m=>m?m.name+"("+m.shader.name+")":"NULL"))+"\n";
 foreach(var i in Object.FindObjectsByType<Image>(FindObjectsSortMode.None))if(i.rectTransform.rect.width>1000||i.name=="Official logo")s+="UI "+i.name+" color="+i.color+" enabled="+i.enabled+" sprite="+i.sprite+" pos="+i.transform.position+" cg="+(i.GetComponentInParent<CanvasGroup>()?i.GetComponentInParent<CanvasGroup>().alpha:-1)+"\n";
 File.WriteAllText(d+"/diagnostic.txt",s);ScreenCapture.CaptureScreenshot(Path.GetFullPath(d+"/UnityPreview.png"));}
}
