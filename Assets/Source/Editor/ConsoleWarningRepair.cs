using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SurgeEngine.Source.Code.UI.MainMenu;

// Explicit request files keep this audit inactive during normal editing and play.
[InitializeOnLoad]
public static class ConsoleWarningRepair
{
    const string Folder="Backups/ConsoleWarnings_20261021";
    const string Menu="Assets/Source/Scenes/MainMenu.unity";
    static double deadline;
    static int phase;
    static int targetWarnings, errors;
    static ConsoleWarningRepair(){EditorApplication.update+=Tick;Application.logMessageReceived+=OnLog;}
    static void Write(string s){File.AppendAllText(Folder+"/verification.txt",s+"\n");}
    static void Check(bool ok,string s){Write((ok?"PASS ":"FAIL ")+s);}
    static void OnLog(string message,string stack,LogType type)
    {
        if(!SessionState.GetBool("ConsoleWarningAudit",false))return;
        if(message.Contains("Please add an 'FMOD Studio Listener'")||message.Contains("RenderImGuiPass is being serialized")){targetWarnings++;Write("WARNING "+message);}
        if(type==LogType.Error||type==LogType.Exception){errors++;Write("ERROR "+message);}
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(!Application.isPlaying)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(SessionState.GetBool("ConsoleWarningRestore",false))
            {SessionState.SetBool("ConsoleWarningRestore",false);EditorSceneManager.OpenScene(Menu);}
            if(!File.Exists(Folder+"/repair.request"))return;
            File.Delete(Folder+"/repair.request");
            try
            {
                EditorSceneManager.OpenScene(Menu);
                var camera=UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Single(c=>c.name=="Camera");
                if(!camera.GetComponent<FMODUnity.StudioListener>())camera.gameObject.AddComponent<FMODUnity.StudioListener>();
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
                File.WriteAllText(Folder+"/verification.txt","");
                var type=Type.GetType("UImGui.Renderer.RenderImGuiPass, UImGui");
                if(type==null)type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UImGui.Renderer.RenderImGuiPass")).FirstOrDefault(t=>t!=null);
                Check(type!=null&&Attribute.IsDefined(type,typeof(SerializableAttribute)),"Loaded HDRP RenderImGuiPass is Serializable");
                Check(File.Exists("Packages/com.psydack.uimgui/package.json"),"Persistent embedded copy of the same installed UImGui version");
                // Old entries describe the previous configuration; the audit records fresh logs.
                typeof(EditorApplication).Assembly.GetType("UnityEditor.LogEntries")?.GetMethod("Clear",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public)?.Invoke(null,null);
                targetWarnings=errors=0;phase=0;deadline=EditorApplication.timeSinceStartup+18;
                SessionState.SetBool("ConsoleWarningAudit",true);EditorApplication.isPlaying=true;
            }
            catch(Exception e){Write("FAIL "+e);Debug.LogException(e);}
            return;
        }
        if(!SessionState.GetBool("ConsoleWarningAudit",false))return;
        if(EditorApplication.timeSinceStartup<deadline)return;
        if(phase==0)
        {
            Check(FMODUnity.StudioListener.ListenerCount==1,"MainMenu has exactly one registered FMOD listener");
            Check(UnityEngine.Object.FindObjectsByType<FMODUnity.StudioListener>(FindObjectsSortMode.None).Count(l=>l.isActiveAndEnabled)==1,"No duplicate menu FMOD listeners");
            Check(FMODUnity.RuntimeManager.StudioSystem.isValid(),"FMOD audio system remains valid");
            Check(UnityEngine.Object.FindObjectsByType<FMODUnity.StudioEventEmitter>(FindObjectsSortMode.None).Any(e=>e.IsPlaying()),"Existing menu audio event is playing");
            Check(targetWarnings==0,"Neither reported warning returns in MainMenu");
            var radical=UnityEngine.Object.FindObjectsByType<StageSlotView>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(s=>s.name=="StageSlot_RadicalHigh");
            radical.GetComponent<Button>().onClick.Invoke();phase=1;deadline=EditorApplication.timeSinceStartup+20;return;
        }
        if(phase==1)
        {
            if(SceneManager.GetActiveScene().name!="radicalHigh")
            {
                Check(false,"RadicalHigh failed to load within audit window");Finish();return;
            }
            Check(FMODUnity.StudioListener.ListenerCount==1,"After loading Radical Highway exactly one FMOD listener remains");
            Check(targetWarnings==0,"Neither reported warning returns after scene transition");
            Check(errors==0,"No runtime errors during menu and level test");
            Finish();
        }
    }
    static void Finish(){File.WriteAllText(Folder+"/audit.done","Warnings="+targetWarnings+" Errors="+errors);SessionState.SetBool("ConsoleWarningAudit",false);SessionState.SetBool("ConsoleWarningRestore",true);EditorApplication.isPlaying=false;}
}
