using System.IO;using UnityEditor;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.HighDefinition;
[InitializeOnLoad]public static class MenuProfilePersistenceFix {
 static MenuProfilePersistenceFix(){EditorApplication.update+=Tick;}
 static void Tick(){const string d="Backups/SonicXInfiniteMenu_20261031";if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(d+"/persist.request"))return;File.Delete(d+"/persist.request");
 var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/SonicXInfinite/Materials/MenuVolume.asset");profile.components.Clear();
 var exposure=profile.Add<Exposure>();exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(9.2f);
 var bloom=profile.Add<Bloom>();bloom.intensity.Override(.25f);bloom.threshold.Override(1.4f);var tone=profile.Add<Tonemapping>();tone.mode.Override(TonemappingMode.ACES);
 foreach(var component in profile.components){AssetDatabase.AddObjectToAsset(component,profile);EditorUtility.SetDirty(component);}EditorUtility.SetDirty(profile);AssetDatabase.SaveAssets();File.WriteAllText(d+"/persist.done","OK: exposure, bloom and tonemapping saved as persistent subassets.");
 }
}
