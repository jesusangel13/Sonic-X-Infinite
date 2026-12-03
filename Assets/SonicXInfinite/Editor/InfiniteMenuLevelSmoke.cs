using System;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.UI;using SonicXInfinite.Menu;
[InitializeOnLoad] public static class InfiniteMenuLevelSmoke {
 const string D="Backups/SonicXInfiniteMenu_20261031";static int step,errors;static double deadline;
 static InfiniteMenuLevelSmoke(){EditorApplication.update+=Tick;Application.logMessageReceived+=(c,s,t)=>{if(SessionState.GetBool("InfiniteLevelSmoke",false)&&(t==LogType.Error||t==LogType.Exception)){errors++;File.AppendAllText(D+"/level-tests.txt","ERROR "+c+"\n"+s+"\n");}};}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
 if(!Application.isPlaying){if(File.Exists(D+"/level.request")){File.Delete(D+"/level.request");File.WriteAllText(D+"/level-tests.txt","");EditorSceneManager.OpenScene("Assets/Source/Scenes/MainMenu.unity");SessionState.SetBool("InfiniteLevelSmoke",true);step=0;errors=0;deadline=EditorApplication.timeSinceStartup+60;EditorApplication.isPlaying=true;}if(SessionState.GetBool("InfiniteLevelFinish",false)){SessionState.SetBool("InfiniteLevelFinish",false);EditorSceneManager.OpenScene(InfiniteMenuSetup.ScenePath);File.WriteAllText(D+"/level.done","Complete");}return;}
 if(!SessionState.GetBool("InfiniteLevelSmoke",false))return;
 if(step==0&&SceneManager.GetActiveScene().name=="SonicXInfinite_MainMenu"&&Time.timeSinceLevelLoad>3){UnityEngine.Object.FindAnyObjectByType<InfiniteMainMenu>().Play();step=1;return;}
 if(step==1){var menu=UnityEngine.Object.FindAnyObjectByType<InfiniteMainMenu>();if(menu&&menu.pages.IsPageOnTop(menu.stages)&&menu.stages.IsActive()){GameObject.Find("StageSlot_RadicalHigh").GetComponent<Button>().onClick.Invoke();step=2;return;}}
 if(step==2&&SceneManager.GetActiveScene().name=="radicalHigh"&&Time.timeSinceLevelLoad>4){File.AppendAllText(D+"/level-tests.txt","PASS Existing Radical Highway slot loads radicalHigh through native SceneLoader\n"+(UnityEngine.Object.FindAnyObjectByType<InfiniteMainMenu>()==null?"PASS ":"FAIL ")+"Menu objects and local music source do not persist into gameplay\n"+(errors==0?"PASS ":"FAIL ")+"Level loading runtime errors="+errors+"\n");Finish();return;}
 if(EditorApplication.timeSinceStartup>deadline){File.AppendAllText(D+"/level-tests.txt","FAIL Native level load timed out at step="+step+" scene="+SceneManager.GetActiveScene().name+"\n");Finish();}
 }
 static void Finish(){SessionState.SetBool("InfiniteLevelSmoke",false);SessionState.SetBool("InfiniteLevelFinish",true);EditorApplication.isPlaying=false;}
}
