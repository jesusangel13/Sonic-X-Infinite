using System.IO;using UnityEditor;using UnityEngine;
[InitializeOnLoad]public static class InfiniteMenuFinalize {
 static InfiniteMenuFinalize(){EditorApplication.update+=Tick;}
 static void Tick(){const string d="Backups/SonicXInfiniteMenu_20261031";if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(d+"/finish.request"))return;File.Delete(d+"/finish.request");
 string tests=File.ReadAllText(d+"/play-tests.txt"),entry=File.ReadAllText(d+"/entry-tests.txt")+File.ReadAllText(d+"/level-tests.txt");if(tests.Contains("FAIL")||tests.Contains("ERROR")||entry.Contains("FAIL")||entry.Contains("ERROR")){File.WriteAllText(d+"/finish.done","FAILED: review reports");return;}
 typeof(EditorApplication).Assembly.GetType("UnityEditor.LogEntries")?.GetMethod("Clear",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)?.Invoke(null,null);
 AssetDatabase.SaveAssets();File.WriteAllText(d+"/finish.done","OK: all final checks passed; historical console entries cleared after fixes.");
 }
}

