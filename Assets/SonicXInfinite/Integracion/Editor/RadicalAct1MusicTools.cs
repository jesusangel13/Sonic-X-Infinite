using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using Stage = SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;

[InitializeOnLoad]
public static class RadicalAct1MusicTools
{
    const string Dir="Logs/RadicalReplacement_20261124/Music/";
    const string Scene="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    const string Track="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Audio/RadicalHighway_Rydeen_User.mp3";
    static bool testing,seeked,wrapped,checkedGoal;static double began;static float previousTime,peak;static RadicalAct1Music music;
    static RadicalAct1MusicTools()
    {
        EditorApplication.update+=Tick;
        Application.logMessageReceived+=(m,s,t)=>{if(testing&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");};
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode && File.Exists(Dir+"setup.request"))
            {
                File.Delete(Dir+"setup.request");Setup();
            }
            if(!EditorApplication.isPlayingOrWillChangePlaymode && File.Exists(Dir+"play.request"))
            {
                File.Delete(Dir+"play.request");RequireScene();testing=true;seeked=wrapped=checkedGoal=false;previousTime=peak=0;music=null;
                File.WriteAllText(Dir+"errors.txt","");began=EditorApplication.timeSinceStartup;EditorApplication.isPlaying=true;
            }
            if(!testing)return;
            if(EditorApplication.timeSinceStartup-began>40){Finish("timeout");return;}
            if(!EditorApplication.isPlaying)return;
            if(!music)music=UnityEngine.Object.FindAnyObjectByType<RadicalAct1Music>();
            if(!music||!music.Source)return;
            if(checkedGoal){if(EditorApplication.timeSinceStartup-began>.5)Finish("finished");return;}
            if(!music.Source.isPlaying)return;
            var source=music.Source;var data=new float[1024];source.GetOutputData(data,0);peak=Mathf.Max(peak,data.Max(v=>Mathf.Abs(v)));
            if(!seeked && source.time>2)
            {
                source.time=Mathf.Max(0,source.clip.length-.4f);previousTime=source.time;seeked=true;
            }
            else if(seeked && !wrapped)
            {
                if(source.time<previousTime-1)wrapped=true;
                previousTime=source.time;
            }
            if(wrapped && source.time>1 && !checkedGoal)
            {
                checkedGoal=true;
                File.WriteAllText(Dir+"playback.json",JsonConvert.SerializeObject(new{clip=source.clip.name,source.clip.length,source.clip.frequency,source.clip.channels,source.loop,source.volume,source.spatialBlend,playing=source.isPlaying,music.Starts,peak,wrapped,sourceCount=UnityEngine.Object.FindObjectsByType<AudioSource>().Count(s=>s.clip==source.clip),condition="Real Play Mode output measured. Seek to final 0.4 seconds used only in test to verify loop boundary."},Formatting.Indented));
                Stage.Instance.Data.State=StageState.Goal;began=EditorApplication.timeSinceStartup;
            }
            // Goal stops playback, so completion is handled below on the next tick.
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");if(testing)Finish("exception");}
        if(testing && checkedGoal && EditorApplication.timeSinceStartup-began>.5)Finish("finished");
    }
    static void RequireScene(){if(SceneManager.GetActiveScene().path!=Scene)throw new InvalidOperationException("Only the Act 1 integration scene may be modified.");}
    static void Setup()
    {
        RequireScene();if(SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Save scene edits first.");
        AssetDatabase.ImportAsset(Track,ImportAssetOptions.ForceSynchronousImport);
        var importer=(AudioImporter)AssetImporter.GetAtPath(Track);var settings=importer.defaultSampleSettings;
        settings.loadType=AudioClipLoadType.Streaming;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.85f;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        importer.defaultSampleSettings=settings;importer.loadInBackground=true;importer.SaveAndReimport();
        var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Track);if(!clip||clip.length<1)throw new Exception("Audio import failed.");
        var root=GameObject.Find("Radical Highway — música de fondo");if(!root)root=new GameObject("Radical Highway — música de fondo");
        var source=root.GetComponent<AudioSource>();if(!source)source=root.AddComponent<AudioSource>();
        source.clip=clip;source.loop=true;source.playOnAwake=false;source.volume=.55f;source.spatialBlend=0;source.priority=32;
        var mixer=Resources.Load<AudioMixer>("Audio/RadicalHighMix");source.outputAudioMixerGroup=mixer?mixer.FindMatchingGroups("Music").FirstOrDefault():null;
        if(!source.outputAudioMixerGroup)throw new Exception("Existing music mixer unavailable.");
        if(!root.GetComponent<RadicalAct1Music>())root.AddComponent<RadicalAct1Music>();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        File.WriteAllText(Dir+"setup.json",JsonConvert.SerializeObject(new{scene=Scene,clip=clip.name,clip.length,clip.frequency,clip.channels,source.loop,source.volume,mixer=source.outputAudioMixerGroup.name},Formatting.Indented));
    }
    static void Finish(string reason)
    {
        File.WriteAllText(Dir+"end.json",JsonConvert.SerializeObject(new{reason,goalStops=music&&music.Source&&!music.Source.isPlaying,wrapped,peak,starts=music?music.Starts:0},Formatting.Indented));
        testing=false;EditorApplication.isPlaying=false;
    }
}


