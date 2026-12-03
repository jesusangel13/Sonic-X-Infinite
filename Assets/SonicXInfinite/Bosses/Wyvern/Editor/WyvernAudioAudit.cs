using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEditor;
using SonicXInfinite.Wyvern;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class WyvernAudioAudit
{
    static int step;static double after,dsp;static StringBuilder log;static UnityEngine.Audio.AudioMixerGroup original;
    static WyvernAudioAudit(){EditorApplication.update+=Tick;}
    static float Peak(AudioSource source){var f=new float[512];source.GetOutputData(f,0);return f.Max(x=>Mathf.Abs(x));}
    static void Tick()
    {
        string path=WyvernArenaBuilder.Log;if(EditorApplication.isCompiling||!EditorApplication.isPlaying)return;var b=Object.FindFirstObjectByType<WyvernBattleManager>();if(!b)return;
        if(File.Exists(path+"audio.request")){File.Delete(path+"audio.request");step=1;after=EditorApplication.timeSinceStartup+.3;dsp=AudioSettings.dspTime;log=new StringBuilder();
            log.AppendLine("Listener pause="+AudioListener.pause+" volume="+AudioListener.volume+" listeners="+Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(a=>a.enabled));log.AppendLine("Editor mute="+typeof(EditorUtility).GetProperty("audioMasterMute",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)?.GetValue(null)+" focused="+Application.isFocused+" rate="+AudioSettings.outputSampleRate);
            log.AppendLine("Source playing="+b.music.Source.isPlaying+" mute="+b.music.Source.mute+" volume="+b.music.Source.volume+" pitch="+b.music.Source.pitch+" clip="+b.music.Source.clip+" load="+b.music.track.loadState+" time="+b.music.Source.time);
            foreach(var name in new[]{"Master","Music","Voices","SFX","Ambience","UI"}){b.audio.mixer.GetFloat(name+"Volume",out float v);log.AppendLine(name+" dB="+v);}b.audio.Play("boost",b.player.Position);b.audio.Voice();foreach(var s in b.GetComponents<AudioSource>().Where(s=>s.isPlaying))Peak(s);var warm=new float[512];AudioListener.GetOutputData(warm,0);
        }
        if(step==0||EditorApplication.timeSinceStartup<after)return;
        if(step==1){log.AppendLine("DSP avance="+(AudioSettings.dspTime-dsp)+" música PCM="+Peak(b.music.Source));foreach(var s in b.GetComponents<AudioSource>().Where(s=>s.isPlaying))log.AppendLine("SOURCE "+s.clip.name+" PCM="+Peak(s));original=b.music.Source.outputAudioMixerGroup;b.music.Source.outputAudioMixerGroup=null;step=2;after=EditorApplication.timeSinceStartup+.4;}
        else if(step==2){log.AppendLine("PCM sin mixer="+Peak(b.music.Source));b.music.Source.outputAudioMixerGroup=original;step=3;after=EditorApplication.timeSinceStartup+.4;}
        else {log.AppendLine("PCM reconectado="+Peak(b.music.Source));var output=new float[512];AudioListener.GetOutputData(output,0);log.AppendLine("SALIDA FINAL PCM="+output.Max(v=>Mathf.Abs(v)));File.WriteAllText(path+"audio_diagnostic.txt",log.ToString());step=0;}
    }
}
