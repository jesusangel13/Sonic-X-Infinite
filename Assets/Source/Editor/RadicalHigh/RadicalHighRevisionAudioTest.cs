using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class RadicalHighRevisionAudioTest {
 const string Folder=RadicalHighRevisionAudit.Folder;static int phase;static float start;static double dsp;static bool[] muted;static AudioSource[] all;static AudioSource siren,rotor;static RadicalHighEncounterDirector director;
 static RadicalHighRevisionAudioTest(){if(File.Exists(Folder+"/audio-test.request")){EditorApplication.update+=Tick;EditorApplication.delayCall+=()=>EditorApplication.delayCall+=()=>{if(!File.Exists(Folder+"/world.request"))EditorApplication.isPlaying=true;};}}
 static void Log(string s)=>File.AppendAllText(Folder+"/audio-tests.txt",s+"\n");
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;try{
 if(phase==0){director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!director||!director.Player||Time.time<3)return;File.Delete(Folder+"/audio-test.request");Log("listener volume="+AudioListener.volume+" paused="+AudioListener.pause+" DSP="+AudioSettings.dspTime+" device="+AudioSettings.GetConfiguration().speakerMode);dsp=AudioSettings.dspTime;
 var mute=typeof(EditorUtility).GetProperty("audioMasterMute",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static);Log("Editor mute="+mute?.GetValue(null));if(mute?.CanWrite==true)mute.SetValue(null,false);AudioListener.pause=false;AudioListener.volume=1;
 foreach(var t in typeof(Editor).Assembly.GetTypes().Where(t=>t.Name=="AudioUtil")){foreach(var prop in t.GetProperties(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static).Where(p=>p.Name.ToLower().Contains("mute")))Log("AudioUtil "+prop.Name+" "+prop.GetValue(null));}
 var car=director.Traffic.First(x=>x.police);car.Activate(director.roads,director.Player,0,25,2);foreach(var col in car.GetComponentsInChildren<Collider>())col.enabled=false;car.GetComponent<RadicalHighDestructible>().enabled=false;car.enabled=false;car.GetComponent<Rigidbody>().isKinematic=true;siren=car.siren;siren.Play();var heli=Object.FindObjectsByType<RadicalHighAirEncounter>().First(x=>!x.jet&&x.engine);rotor=heli.engine;director.enabled=false;foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;rotor.transform.position=director.Player.transform.position+Vector3.up*8+Vector3.right*12;rotor.Play();all=Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None);muted=all.Select(a=>a.mute).ToArray();foreach(var a in all)a.mute=a!=siren;start=Time.time;phase=1;return;}
 if(phase==1){if(Time.time-start<2)return;Log("SIREN isolate source="+RMS(siren)+" mixed="+Mix()+" playing="+siren.isPlaying+" virtual="+siren.isVirtual+" samples="+siren.timeSamples+" mute="+siren.mute+" distance="+Vector3.Distance(siren.transform.position,Object.FindObjectsByType<AudioListener>().First(x=>x.enabled).transform.position)+" bus="+siren.outputAudioMixerGroup.name+" listener="+Object.FindObjectsByType<AudioListener>().Count(x=>x.enabled));foreach(var a in all)if(a)a.mute=a!=rotor;start=Time.time;phase=2;return;}
 if(phase==2){if(Time.time-start<2)return;Log("ROTOR isolate source="+RMS(rotor)+" mixed="+Mix()+" playing="+rotor.isPlaying+" virtual="+rotor.isVirtual+" samples="+rotor.timeSamples+" distance="+Vector3.Distance(rotor.transform.position,Object.FindObjectsByType<AudioListener>().First(x=>x.enabled).transform.position));for(int i=0;i<all.Length;i++)if(all[i])all[i].mute=muted[i];Log("DSP advanced="+(AudioSettings.dspTime-dsp));ScreenCapture.CaptureScreenshot(Folder+"/clean-sign-gameplay.png");start=Time.time;phase=3;return;}
 if(phase==3){if(Time.time-start<1)return;EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }catch(Exception e){Log("FAIL "+e);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
 static float RMS(AudioSource a){float[] data=new float[512];a.GetOutputData(data,0);return Mathf.Sqrt(data.Sum(x=>x*x)/data.Length);}
 static float Mix(){float[] data=new float[512];AudioListener.GetOutputData(data,0);return Mathf.Sqrt(data.Sum(x=>x*x)/data.Length);}
}

