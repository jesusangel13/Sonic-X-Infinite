using System;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.SceneManagement;using SonicXInfinite.Menu;
[InitializeOnLoad] public static class InfiniteMenuEntryTest {
 const string D="Backups/SonicXInfiniteMenu_20261031";static double started;static int state,errors;
 static InfiniteMenuEntryTest(){EditorApplication.update+=Tick;Application.logMessageReceived+=(c,s,t)=>{if(SessionState.GetBool("InfiniteEntry",false)&&(t==LogType.Error||t==LogType.Exception)){errors++;File.AppendAllText(D+"/entry-tests.txt","ERROR "+c+"\n");}};}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
 if(!Application.isPlaying){if(File.Exists(D+"/entry.request")){File.Delete(D+"/entry.request");File.WriteAllText(D+"/entry-tests.txt","");EditorSceneManager.OpenScene("Assets/Source/Scenes/MainMenu.unity");SessionState.SetBool("InfiniteEntry",true);state=0;errors=0;started=EditorApplication.timeSinceStartup;EditorApplication.isPlaying=true;}
 if(SessionState.GetBool("InfiniteEntryFinish",false)){SessionState.SetBool("InfiniteEntryFinish",false);File.AppendAllText(D+"/entry-tests.txt","PASS Quit stops Play Mode and leaves Unity open\n"+(errors==0?"PASS ":"FAIL ")+"Entry and quit runtime errors="+errors+"\n");EditorSceneManager.OpenScene(InfiniteMenuSetup.ScenePath);File.WriteAllText(D+"/entry.done","Complete");}return;}
 if(!SessionState.GetBool("InfiniteEntry",false))return;
 if(state==0&&SceneManager.GetActiveScene().name=="SonicXInfinite_MainMenu"&&Time.timeSinceLevelLoad>3){var m=UnityEngine.Object.FindAnyObjectByType<InfiniteMainMenu>();File.AppendAllText(D+"/entry-tests.txt",(m&&m.pages.IsPageOnTop(m.main)?"PASS ":"FAIL ")+"Existing MainMenu entry redirects to cinematic menu\n");File.AppendAllText(D+"/entry-tests.txt",(UnityEngine.Object.FindObjectsByType<FMODUnity.StudioListener>(FindObjectsSortMode.None).Length==1?"PASS ":"FAIL ")+"Exactly one FMOD listener after menu entry\n");state=1;File.WriteAllText(D+"/mouse-ready.txt","Ready for physical mouse test; select Credits, Back, then Play and Back.");}
 if(File.Exists(D+"/quit.request")){try{File.Delete(D+"/quit.request");}catch(IOException){return;}SessionState.SetBool("InfiniteEntry",false);SessionState.SetBool("InfiniteEntryFinish",true);UnityEngine.Object.FindAnyObjectByType<InfiniteMainMenu>().Quit();}
 if(state==0&&EditorApplication.timeSinceStartup-started>25){File.AppendAllText(D+"/entry-tests.txt","FAIL Entry timed out\n");SessionState.SetBool("InfiniteEntry",false);EditorApplication.isPlaying=false;}
 }
}

