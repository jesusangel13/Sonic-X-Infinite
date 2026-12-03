using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SurgeEngine.RadicalCover;
using SurgeEngine.Source.Code.UI.MainMenu;
using SurgeEngine.Source.Code.UI.Pages.Baseline;

[InitializeOnLoad]
public static class RadicalCoverSetup
{
    const string Report="Backups/RadicalCover_20261021";
    const string Scene="Assets/Source/Scenes/MainMenu.unity";
    const string Art="Assets/Source/UI/RadicalHighCover/Sonic_vs_SirLancelot.png";
    static int step=-1;
    static double deadline;
    static StageSlotView[] slots;
    static StageSlotView radical;
    static RadicalCoverPresentation cover;
    static int errors;
    static RadicalCoverSetup(){EditorApplication.update+=Tick; Application.logMessageReceived+=LogError;}
    static void LogError(string c,string s,LogType t){if(SessionState.GetBool("RadicalCoverTest",false)&&(t==LogType.Error||t==LogType.Exception)){errors++;Log("ERROR "+c);}}
    static void Log(string s){File.AppendAllText(Report+"/verification.txt",s+"\n");}
    static void Check(bool ok,string s){Log((ok?"PASS ":"FAIL ")+s);}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(!Application.isPlaying)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(File.Exists(Report+"/setup.request"))
            {
                File.Delete(Report+"/setup.request");
                try{Build();File.WriteAllText(Report+"/setup.done","OK");}catch(Exception e){File.WriteAllText(Report+"/setup.done",e.ToString());Debug.LogException(e);}
            }
            if(File.Exists(Report+"/play.request"))
            {
                File.Delete(Report+"/play.request");File.WriteAllText(Report+"/verification.txt","");
                EditorSceneManager.OpenScene(Scene);SessionState.SetBool("RadicalCoverTest",true);step=-1;errors=0;EditorApplication.isPlaying=true;
            }
            if(SessionState.GetBool("RadicalCoverRestore",false))
            {SessionState.SetBool("RadicalCoverRestore",false);EditorSceneManager.OpenScene(Scene);}
            return;
        }
        if(!SessionState.GetBool("RadicalCoverTest",false))return;
        if(step==-1)
        {
            if(Time.timeSinceLevelLoad<3)return;
            cover=UnityEngine.Object.FindAnyObjectByType<RadicalCoverPresentation>();
            slots=UnityEngine.Object.FindObjectsByType<StageSlotView>(FindObjectsInactive.Include,FindObjectsSortMode.None);
            radical=slots.First(s=>s.name=="StageSlot_RadicalHigh");
            var page=radical.GetComponentInParent<Page>();
            UnityEngine.Object.FindObjectsByType<PageController>(FindObjectsSortMode.None).First(p=>page.transform.IsChildOf(p.transform)).Push(page);
            Select(radical);step=0;deadline=EditorApplication.timeSinceStartup+2;return;
        }
        if(step!=4&&EditorApplication.timeSinceStartup<deadline)return;
        if(step==0)
        {
            Check(cover.presentation.activeInHierarchy&&!cover.originalImage.enabled&&!cover.originalTitle.enabled,"Radical Highway scoped presentation active");
            var image=cover.presentation.GetComponentsInChildren<Image>().First(i=>i.sprite==cover.cover);
            Check(image.preserveAspect&&image.type==Image.Type.Simple,"Full original artwork, aspect preserved, no crop");
            Check(cover.presentation.GetComponentsInChildren<Graphic>().All(g=>!g.raycastTarget),"Decoration does not intercept selection or start controls");
            Check(radical.GetComponent<Button>().interactable,"Original Radical Highway button is interactable");
            ScreenCapture.CaptureScreenshot(Path.GetFullPath(Report+"/RadicalHigh_PlayMode.png"));
            step=1;deadline=EditorApplication.timeSinceStartup+2;return;
        }
        if(step==1){Select(slots.First(s=>s!=radical));step=2;deadline=EditorApplication.timeSinceStartup+1;return;}
        if(step==2)
        {
            Check(!cover.presentation.activeSelf&&cover.originalImage.enabled&&cover.originalTitle.enabled,"Other stage restores original image and title");
            ScreenCapture.CaptureScreenshot(Path.GetFullPath(Report+"/OtherStage_PlayMode.png"));
            Select(radical);step=3;deadline=EditorApplication.timeSinceStartup+1;return;
        }
        if(step==3)
        {
            Check(cover.presentation.activeSelf,"Re-selecting Radical Highway restores neon presentation");
            File.WriteAllText(Report+"/ready.txt","Awaiting original start button click in Play Mode");
            step=4;deadline=EditorApplication.timeSinceStartup+180;return;
        }
        if(step==4&&SceneManager.GetActiveScene().name=="radicalHigh")Finish();
        else if(step==4&&EditorApplication.timeSinceStartup>=deadline){Check(false,"Timed out waiting for start button");Finish();}
    }
    static void Finish()
    {
        Check(SceneManager.GetActiveScene().name=="radicalHigh","Original start button loads radicalHigh through SceneLoader");
        Check(errors==0,"No new errors during menu and level loading ("+errors+")");
        SessionState.SetBool("RadicalCoverTest",false);SessionState.SetBool("RadicalCoverRestore",true);EditorApplication.isPlaying=false;
    }
    static void Select(StageSlotView s){EventSystem.current.SetSelectedGameObject(null);EventSystem.current.SetSelectedGameObject(s.gameObject);}
    static RectTransform Rect(string n,Transform parent,Vector2 min,Vector2 max,Vector2 low,Vector2 high)
    {
        var r=new GameObject(n,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=low;r.offsetMax=high;return r;
    }
    static Image Panel(string n,Transform parent,Vector2 min,Vector2 max,Vector2 low,Vector2 high,Color color)
    {var i=Rect(n,parent,min,max,low,high).gameObject.AddComponent<Image>();i.color=color;i.raycastTarget=false;return i;}
    static void Build()
    {
        AssetDatabase.ImportAsset(Art,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(Art);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.maxTextureSize=2048;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art);
        EditorSceneManager.OpenScene(Scene);
        var s=UnityEngine.Object.FindObjectsByType<StageSlotView>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(v=>v.name=="StageSlot_RadicalHigh");
        var so=new SerializedObject(s);
        var data=so.FindProperty("stageSlot").objectReferenceValue;var ds=new SerializedObject(data);ds.FindProperty("image").objectReferenceValue=sprite;ds.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(data);
        var original=(Image)so.FindProperty("stageImage").objectReferenceValue;
        var title=(TMP_Text)so.FindProperty("stageName").objectReferenceValue;
        if(original.GetComponent<RadicalCoverPresentation>())
        {
            var existing=original.GetComponent<RadicalCoverPresentation>();
            var frame=existing.presentation.GetComponentInChildren<RadicalCoverFrame>(true);
            if(!frame.GetComponent<CanvasRenderer>())frame.gameObject.AddComponent<CanvasRenderer>();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());return;
        }
        var p=original.gameObject.AddComponent<RadicalCoverPresentation>();p.originalImage=original;p.originalTitle=title;p.cover=sprite;
        var root=Rect("Radical Highway — Neon Cover",original.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        p.presentation=root.gameObject;
        Panel("Navy presentation card",root,Vector2.zero,Vector2.one,new Vector2(-25,-125),new Vector2(25,30),new Color(.004f,.018f,.065f,.93f));
        var art=Panel("Sonic vs Sir Lancelot — full artwork",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,Color.white);art.sprite=sprite;art.preserveAspect=true;
        Rect("Animated neon frame and energy",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero).gameObject.AddComponent<RadicalCoverFrame>().raycastTarget=false;
        Panel("Title accent cyan",root,Vector2.zero,Vector2.zero,new Vector2(0,-105),new Vector2(70,-102),new Color(.02f,.7f,1));
        Panel("Title accent magenta",root,new Vector2(1,0),new Vector2(1,0),new Vector2(-70,-105),new Vector2(0,-102),new Color(1,.1f,.4f));
        var tr=Rect("RADICAL HIGHWAY",root,new Vector2(0,0),new Vector2(1,0),new Vector2(12,-100),new Vector2(-12,-27));
        var text=tr.gameObject.AddComponent<TextMeshProUGUI>();text.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Source/Fonts/Involve-Bold SDF.asset");
        if(!text.font)text.font=title.font;
        text.text="RADICAL HIGHWAY";text.fontSize=56;text.enableAutoSizing=true;text.fontSizeMin=24;text.fontSizeMax=56;text.alignment=TextAlignmentOptions.Center;text.textWrappingMode=TextWrappingModes.NoWrap;text.characterSpacing=5;text.raycastTarget=false;
        text.color=new Color(.87f,.96f,1);var shadow=tr.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(.02f,.3f,1,.7f);shadow.effectDistance=new Vector2(0,-2);
        root.gameObject.SetActive(false);EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
    }
}

