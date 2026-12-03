using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SurgeEngine.Source.Code.Gameplay.UI;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class RadicalHighRevisionSetup {
 public const string Folder=RadicalHighRevisionAudit.Folder;
 static RadicalHighRevisionSetup(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/ui.request"))return;File.Delete(Folder+"/ui.request");try{UI();var music=Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(a=>a.clip&&a.clip.name.Contains("Fusion Remix"));if(!music.GetComponent<RadicalHighStageMusic>())music.gameObject.AddComponent<RadicalHighStageMusic>();music.volume=.7f;AssetDatabase.SaveAssets();var scene=music.gameObject.scene;EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.WriteAllText(Folder+"/ui-integrated.txt","Results columns, six rows, distinct total/rank, native Sonic render/timeline preserved. Level AudioSource fades on native StageState.Goal.");Debug.Log("REVISION UI COMPLETE");}catch(Exception e){File.WriteAllText(Folder+"/ui-error.txt",e.ToString());Debug.LogException(e);}}
 static void Rect(RectTransform t,Vector2 min,Vector2 max,Vector2 pivot,Vector2 position,Vector2 size){t.anchorMin=min;t.anchorMax=max;t.pivot=pivot;t.anchoredPosition=position;t.sizeDelta=size;t.localScale=Vector3.one;}
 static void Text(TMP_Text t,float size,TextAlignmentOptions align){t.fontSize=size;t.enableAutoSizing=false;t.enableWordWrapping=false;t.overflowMode=TextOverflowModes.Overflow;t.alignment=align;t.margin=Vector4.zero;t.raycastTarget=false;}
 static void UI(){const string path="Assets/Source/Prefabs/HE1/GoalRing/GoalRingScreen.prefab";var g=PrefabUtility.LoadPrefabContents(path);try{
 var scaler=g.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;scaler.matchWidthOrHeight=1;
 var panel=g.transform.Find("RankPanel");var title=panel.Find("Title").GetComponent<TMP_Text>();title.text="RESULTADOS";Text(title,80,TextAlignmentOptions.Left);Rect(title.rectTransform,new Vector2(.045f,1),new Vector2(.61f,1),new Vector2(0,1),new Vector2(0,-55),new Vector2(0,105));
 string[] names={"TimeBar","TimeBonus","ScoreBar","RingBonus","TotalScoreBar"};string[] labels={"Tiempo completado","Bonificación de tiempo","Puntuación base","Bonificación de anillos","Puntuación total"};float[] ys={-230,-318,-494,-582,-710};
 for(int i=0;i<names.Length;i++){var row=panel.Find(names[i]).GetComponent<RectTransform>();if(PrefabUtility.IsAnyPrefabInstanceRoot(row.gameObject))PrefabUtility.UnpackPrefabInstance(row.gameObject,PrefabUnpackMode.OutermostRoot,InteractionMode.AutomatedAction);Rect(row,new Vector2(.045f,1),new Vector2(.575f,1),new Vector2(0,1),new Vector2(0,ys[i]),new Vector2(0,64));var label=row.GetComponentInChildren<TMP_Text>();var value=label.transform.GetChild(0).GetComponent<TMP_Text>();value.transform.SetParent(row,false);label.text=labels[i];Text(label,i==4?38:32,TextAlignmentOptions.MidlineLeft);Text(value,i==4?48:38,TextAlignmentOptions.MidlineRight);Rect(label.rectTransform,Vector2.zero,new Vector2(.66f,1),new Vector2(0,.5f),Vector2.zero,Vector2.zero);Rect(value.rectTransform,new Vector2(.69f,0),Vector2.one,new Vector2(1,.5f),Vector2.zero,Vector2.zero);label.color=i==4?new Color(.35f,.95f,1):Color.white;value.color=i==4?new Color(.35f,.95f,1):Color.white;}
 var previousCount=panel.Find("CollectedRings");if(previousCount)Object.DestroyImmediate(previousCount.gameObject);var ringRow=new GameObject("CollectedRings",typeof(RectTransform));ringRow.transform.SetParent(panel,false);Rect((RectTransform)ringRow.transform,new Vector2(.045f,1),new Vector2(.575f,1),new Vector2(0,1),new Vector2(0,-406),new Vector2(0,64));
 TMP_Text Add(string n,string text,Vector2 min,Vector2 max,TextAlignmentOptions align){var o=new GameObject(n,typeof(RectTransform));o.transform.SetParent(ringRow.transform,false);var t=o.AddComponent<TextMeshProUGUI>();t.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Source/Fonts/RadicalHigh Spanish Fallback.asset");t.text=text;Text(t,32,align);Rect(t.rectTransform,min,max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);return t;}
 Add("Label","Anillos recogidos",Vector2.zero,new Vector2(.66f,1),TextAlignmentOptions.MidlineLeft);var count=Add("Value","000",new Vector2(.69f,0),Vector2.one,TextAlignmentOptions.MidlineRight);count.fontSize=38;var so=new SerializedObject(g.GetComponent<GoalRingScreen>());so.FindProperty("ringCountText").objectReferenceValue=count;so.ApplyModifiedPropertiesWithoutUndo();
 var bar=panel.Find("Bar").GetComponent<RectTransform>();Rect(bar,new Vector2(.045f,1),new Vector2(.575f,1),new Vector2(0,1),new Vector2(0,-680),new Vector2(0,3));
 var slider=panel.Find("RankSlider").GetComponent<RectTransform>();Rect(slider,new Vector2(.045f,0),new Vector2(.40f,0),new Vector2(0,0),new Vector2(0,200),new Vector2(0,18));var rank=slider.Find("Text").GetComponent<TMP_Text>();Text(rank,120,TextAlignmentOptions.Center);Rect(rank.rectTransform,new Vector2(1,.5f),new Vector2(1,.5f),new Vector2(0,.5f),new Vector2(25,0),new Vector2(150,150));
 var buttons=panel.Find("ButtonsContainer").GetComponent<RectTransform>();Rect(buttons,new Vector2(.045f,0),new Vector2(.045f,0),Vector2.zero,new Vector2(0,48),new Vector2(650,70));var layout=buttons.GetComponent<HorizontalLayoutGroup>();layout.spacing=30;layout.childControlWidth=false;layout.childControlHeight=false;layout.childForceExpandWidth=false;layout.childForceExpandHeight=false;foreach(var b in buttons.GetComponentsInChildren<Button>(true)){b.GetComponent<RectTransform>().sizeDelta=new Vector2(290,70);var t=b.GetComponentInChildren<TMP_Text>();Text(t,38,TextAlignmentOptions.Center);}
 PrefabUtility.SaveAsPrefabAsset(g,path);
 }finally{PrefabUtility.UnloadPrefabContents(g);}}
}

