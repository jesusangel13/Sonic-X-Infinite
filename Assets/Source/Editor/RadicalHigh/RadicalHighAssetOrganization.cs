using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
[InitializeOnLoad]
public static class RadicalHighAssetOrganization
{
 static RadicalHighAssetOrganization(){EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var folder=RadicalHighDynamicSetup.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"/organize.request"))return;File.Delete(folder+"/organize.request");var text=new StringBuilder();
  var names=new[]{"2012_lexus_lfa_-_patrol","helicopter_military"};
  foreach(var name in names)
  {
   string old="Assets/Source/Scenes/Stages/"+name,newPath="Assets/Source/Models/Props/"+name;if(!AssetDatabase.IsValidFolder(old))continue;
   var guids=AssetDatabase.FindAssets("",new[]{old}).Select(g=>(guid:g,path:AssetDatabase.GUIDToAssetPath(g))).ToArray();var error=AssetDatabase.MoveAsset(old,newPath);if(!string.IsNullOrEmpty(error))throw new System.IO.IOException(error);
   int preserved=guids.Count(a=>AssetDatabase.GUIDToAssetPath(a.guid)==a.path.Replace(old,newPath));text.AppendLine(old+" -> "+newPath+" preserved="+preserved+"/"+guids.Length);
   foreach(var file in Directory.GetFiles("Assets/Source/Editor/RadicalHigh","*.cs")){var source=File.ReadAllText(file);var updated=source.Replace(old,newPath);if(source!=updated)File.WriteAllText(file,updated);}
  }
  File.WriteAllText(folder+"/organization.txt",text.ToString());AssetDatabase.SaveAssets();AssetDatabase.Refresh();
 }
}
