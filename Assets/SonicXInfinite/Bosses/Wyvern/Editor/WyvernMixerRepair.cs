using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine.Audio;
using UnityEditor;
[InitializeOnLoad]public static class WyvernMixerRepair
{
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    static WyvernMixerRepair(){EditorApplication.update+=Tick;}
    static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(File.Exists(WyvernArenaBuilder.Log+"mixerfix.request")){File.Delete(WyvernArenaBuilder.Log+"mixerfix.request");try{Repair();}catch(Exception e){File.WriteAllText(WyvernArenaBuilder.Log+"mixer_repair_error.txt",e.ToString());UnityEngine.Debug.LogException(e);}return;}
        if(!File.Exists(WyvernArenaBuilder.Log+"mixerinfo.request"))return;File.Delete(WyvernArenaBuilder.Log+"mixerinfo.request");var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(WyvernArenaBuilder.Root+"Audio/WyvernArenaMix.mixer");var types=new[]{mixer.GetType(),mixer.FindMatchingGroups("").First().GetType()};var log=new System.Text.StringBuilder();foreach(var type in types){log.AppendLine("TYPE "+type.FullName);foreach(var method in type.GetMethods(Flags).Where(m=>new[]{"Create","Group","Child","Expos","Value","Snapshot","Volume","Pitch","Start"}.Any(k=>m.Name.Contains(k))))log.AppendLine(method.ToString());foreach(var property in type.GetProperties(Flags))log.AppendLine("PROPERTY "+property);}File.WriteAllText(WyvernArenaBuilder.Log+"mixer_api.txt",log.ToString());}
    [MenuItem("Tools/Sonic X Infinite/Wyvern/Reconstruir mezcla nativa")]
    public static void Repair()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Salir de Play para reconstruir la mezcla.");
        string target=WyvernArenaBuilder.Root+"Audio/WyvernArenaMix.mixer",temp=WyvernArenaBuilder.Root+"Audio/WyvernNativeConstruction.mixer";
        if(File.Exists(temp))AssetDatabase.DeleteAsset(temp);var previous=AssetDatabase.LoadAssetAtPath<AudioMixer>(target);var controllerType=previous.GetType();
        var controller=(AudioMixer)controllerType.GetMethod("CreateMixerControllerAtPath",Flags).Invoke(null,new object[]{temp});
        var master=controllerType.GetProperty("masterGroup",Flags).GetValue(controller);var groupType=master.GetType();var snapshot=controllerType.GetProperty("TargetSnapshot",Flags).GetValue(controller);var groups=Array.CreateInstance(groupType,5);
        string[] names={"Music","Voices","SFX","Ambience","UI"};for(int i=0;i<names.Length;i++){var group=controllerType.GetMethod("CreateNewGroup",Flags).Invoke(controller,new object[]{names[i],false});groups.SetValue(group,i);groupType.GetMethod("SetValueForVolume",Flags).Invoke(group,new[]{controller,snapshot,(object)0f});groupType.GetMethod("SetValueForPitch",Flags).Invoke(group,new[]{controller,snapshot,(object)1f});}
        groupType.GetProperty("children",Flags).SetValue(master,groups);groupType.GetMethod("SetValueForVolume",Flags).Invoke(master,new[]{controller,snapshot,(object)(-3f)});groupType.GetMethod("SetValueForPitch",Flags).Invoke(master,new[]{controller,snapshot,(object)1f});
        var exposedProperty=controllerType.GetProperty("exposedParameters",Flags);var exposedType=exposedProperty.PropertyType.GetElementType();var exposed=Array.CreateInstance(exposedType,6);
        for(int i=0;i<6;i++){var group=i==0?master:groups.GetValue(i-1);var parameter=Activator.CreateInstance(exposedType);var guid=groupType.GetMethod("GetGUIDForVolume",Flags).Invoke(group,null);exposedType.GetFields(Flags).First(f=>f.FieldType==guid.GetType()).SetValue(parameter,guid);exposedType.GetFields(Flags).First(f=>f.FieldType==typeof(string)).SetValue(parameter,(i==0?"Master":names[i-1])+"Volume");exposed.SetValue(parameter,i);}
        exposedProperty.SetValue(controller,exposed);
        var viewsProperty=controllerType.GetProperty("views",Flags);var viewType=viewsProperty.PropertyType.GetElementType();var view=Activator.CreateInstance(viewType);var idType=groupType.GetProperty("groupID",Flags).PropertyType;var ids=Array.CreateInstance(idType,6);for(int i=0;i<6;i++)ids.SetValue(groupType.GetProperty("groupID",Flags).GetValue(i==0?master:groups.GetValue(i-1)),i);viewType.GetFields(Flags).First(f=>f.FieldType.IsArray).SetValue(view,ids);viewType.GetFields(Flags).First(f=>f.FieldType==typeof(string)).SetValue(view,"Wyvern Arena");var views=Array.CreateInstance(viewType,1);views.SetValue(view,0);viewsProperty.SetValue(controller,views);controllerType.GetProperty("currentViewIndex",Flags).SetValue(controller,0);
        EditorUtility.SetDirty(controller);EditorUtility.SetDirty((UnityEngine.Object)master);EditorUtility.SetDirty((UnityEngine.Object)snapshot);foreach(UnityEngine.Object group in groups)EditorUtility.SetDirty(group);AssetDatabase.SaveAssets();
        string yaml=File.ReadAllText(temp);File.WriteAllText(target,yaml.Replace("m_Name: WyvernNativeConstruction","m_Name: WyvernArenaMix"));AssetDatabase.ImportAsset(target,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);AssetDatabase.DeleteAsset(temp);AssetDatabase.SaveAssets();
        File.WriteAllText(WyvernArenaBuilder.Log+"mixer_repaired.txt","Mezclador creado mediante API nativa. GUID de asset conservado. 5 grupos y Master; pitch=1; volúmenes expuestos.");WyvernArenaBuilder.Build();
    }
}

