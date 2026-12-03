using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class ConfigurarMusicaSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 const string Request="Temp/SilverIntegrationRequests/music.request";
 const string Track=Root+"Audio/Silver/Vs_Silver_ReferenciaUsuario.mp3";
 static ConfigurarMusicaSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request)||SceneManager.GetActiveScene().isDirty)return;try{File.Delete(Request);}catch(IOException){return;}try{Build();}catch(Exception e){File.WriteAllText(Root+"Informes/Silver_musica_error.txt",e.ToString());Debug.LogException(e);}}
 static void Build(){
  AssetDatabase.ImportAsset(Track,ImportAssetOptions.ForceSynchronousImport);var importer=(AudioImporter)AssetImporter.GetAtPath(Track);var settings=importer.defaultSampleSettings;settings.loadType=AudioClipLoadType.Streaming;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.9f;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;importer.defaultSampleSettings=settings;importer.loadInBackground=true;importer.SaveAndReimport();
  var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Track);if(!clip||clip.length<1)throw new InvalidOperationException("Track did not import.");
  var scene=EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/jefe.unity");var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();if(!boss)throw new InvalidOperationException("Silver battle missing.");
  var music=boss.GetComponent<SilverBattleMusic>();if(!music)music=boss.gameObject.AddComponent<SilverBattleMusic>();var child=boss.transform.Find("Silver battle music");if(!child){child=new GameObject("Silver battle music").transform;child.SetParent(boss.transform,false);}var source=child.GetComponent<AudioSource>();if(!source)source=child.gameObject.AddComponent<AudioSource>();source.clip=clip;source.playOnAwake=false;source.loop=true;source.volume=0;source.spatialBlend=0;source.priority=32;
  var mixer=Resources.Load<AudioMixer>("Audio/RadicalHighMix");source.outputAudioMixerGroup=mixer?mixer.FindMatchingGroups("Music").FirstOrDefault():null;if(!source.outputAudioMixerGroup)throw new InvalidOperationException("Existing Music mixer group unavailable.");
  music.battle=boss;music.source=source;EditorUtility.SetDirty(music);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  File.WriteAllText(Root+"Informes/Silver_musica_configuracion.txt",$"Track={clip.name}; seconds={clip.length:F3}; channels={clip.channels}; Hz={clip.frequency}; streaming=True; mixer={source.outputAudioMixerGroup.name}; loop=True. Source supplied and requested by user for this local project; redistribution rights not verified. Playback test pending.");
 }
}
