using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;

[InitializeOnLoad]
public static class ProbarMusicaSilver
{
 const string Request="Temp/SilverIntegrationRequests/test_music.request";const string Report="Assets/SonicXInfinite/Integracion/Informes/Silver_musica_PlayMode.txt";
 static int samples;static double next;static bool active;
 static ProbarMusicaSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(!EditorApplication.isPlaying){active=false;return;}
  if(File.Exists(Request)){try{File.Delete(Request);}catch(IOException){return;}active=true;samples=0;next=EditorApplication.timeSinceStartup+2;File.WriteAllText(Report,"Live Play Mode audio output probe. Hardware speaker listening not available.\n");}
  if(!active||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+3;
  var music=UnityEngine.Object.FindAnyObjectByType<SilverBattleMusic>();if(!music||!music.source)return;
  var data=new float[1024];music.source.GetOutputData(data,0);double energy=0;foreach(float sample in data)energy+=sample*sample;double rms=System.Math.Sqrt(energy/data.Length);
  int copies=UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Count(s=>s.isPlaying&&s.clip==music.source.clip);
  string stage="none";if(Stage.Instance&&Stage.Instance.BackgroundMusicEmitter){var e=Stage.Instance.BackgroundMusicEmitter.EventInstance;if(e.isValid()){e.getPaused(out bool paused);stage="paused="+paused;}}
  File.AppendAllText(Report,$"t={Time.time:F2}; playing={music.Playing}; starts={music.Starts}; cursor={music.source.time:F3}; volume={music.source.volume:F3}; RMS={rms:F6}; activeCopies={copies}; stageFMOD={stage}\n");
  samples++;if(samples>=3)active=false;
 }
}
