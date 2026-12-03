using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using TMPro;
using SurgeEngine.Source.Code.UI.OptionBars;
using SurgeEngine.Source.Code.Infrastructure.Tools.Managers.UI;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighProMenuTests
{
 static string Folder=>RadicalHighProAudit.Folder;static int phase;static float start;static bool held;
 static RadicalHighProMenuTests(){if(File.Exists(Folder+"/menu-tests.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/menu-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Key(params Key[] keys){if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(keys));held=keys.Length>0;}
 static Button Button(string label)=>Object.FindObjectsByType<Button>().First(b=>b.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==label));
 static void Submit(string text){EventSystem.current.SetSelectedGameObject(Button(text).gameObject);Key(UnityEngine.InputSystem.Key.Enter);}
 static void Next(int n){phase=n;start=Time.unscaledTime;}
 static void Capture(string name){ScreenCapture.CaptureScreenshot(Folder+"/"+name+".png");Log(name+" visible="+string.Join(" | ",Object.FindObjectsByType<TMP_Text>().Where(t=>t.enabled&&t.gameObject.activeInHierarchy).Select(t=>t.text).Distinct()));}
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;try{if(held&&Time.unscaledTime-start>.18f)Key();if(phase==0){if(SceneManager.GetActiveScene().name!="MainMenu"||Time.unscaledTime<2||!EventSystem.current)return;File.Delete(Folder+"/menu-tests.request");Capture("menu-principal");Submit("Jugar");Next(1);return;}if(Time.unscaledTime-start<.8f)return;
 switch(phase){case 1:Capture("selector-niveles");Log("stageSlots="+Object.FindObjectsByType<SurgeEngine.Source.Code.UI.MainMenu.StageSlotView>().Length);Key(UnityEngine.InputSystem.Key.Escape);Next(2);break;
 case 2:Submit("Ajustes");Next(3);break;
 case 3:Capture("ajustes-pantalla");var display=Object.FindAnyObjectByType<UserDisplayUI>();var so=new SerializedObject(display);var fps=(NavigationOptionBar)so.FindProperty("frameRateLimitBar").objectReferenceValue;fps.Set(4);fps.Next();Log("FPS wraps120to="+fps.CurrentValue);fps.Set(4);Key(UnityEngine.InputSystem.Key.E);Next(4);break;
 case 4:Capture("ajustes-video");Key(UnityEngine.InputSystem.Key.E);Next(5);break;
 case 5:Capture("ajustes-juego");Key(UnityEngine.InputSystem.Key.E);Next(6);break;
 case 6:Capture("ajustes-audio");Key(UnityEngine.InputSystem.Key.E);Next(7);break;
 case 7:Capture("ajustes-controles");Key(UnityEngine.InputSystem.Key.X);Next(8);break;
 case 8:Capture("ajustes-guardados");Key(UnityEngine.InputSystem.Key.Escape);Next(9);break;
 case 9:Submit("Jugar");Next(10);break;
 case 10:EventSystem.current.SetSelectedGameObject(Button("Radical Highway").gameObject);Capture("selector-radical-highway");Key(UnityEngine.InputSystem.Key.Enter);Next(11);break;
 case 11:if(SceneManager.GetActiveScene().name!="radicalHigh"){if(Time.unscaledTime-start>25)throw new Exception("Stage selection did not load radicalHigh");return;}Log("Native stage button loaded radicalHigh. Keyboard submit, back, tabs and save exercised.");EditorApplication.update-=Tick;break;
 }}catch(Exception e){Log("FAIL "+e);EditorApplication.update-=Tick;Key();EditorApplication.isPlaying=false;}}
}
