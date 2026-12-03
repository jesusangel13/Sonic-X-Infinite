using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using UnityEngine.TextCore.LowLevel;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
[InitializeOnLoad]
public static class RadicalHighProPolish
{
 static RadicalHighProPolish(){EditorApplication.delayCall+=Run;}
 static void Run(){var folder=RadicalHighProAudit.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"/polish.request"))return;File.Delete(folder+"/polish.request");try{
 const string chars="áéíóúÁÉÍÓÚñÑüÜ¿¡";const string path="Assets/Source/Fonts/RadicalHigh Spanish Fallback.asset";
 var fallback=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);if(!fallback){var source=AssetDatabase.LoadAssetAtPath<Font>("Assets/Source/Fonts/Rubik-VariableFont_wght.ttf");fallback=TMP_FontAsset.CreateFontAsset(source,90,9,GlyphRenderMode.SDFAA,1024,1024,AtlasPopulationMode.Dynamic);fallback.name="RadicalHigh Spanish Fallback";AssetDatabase.CreateAsset(fallback,path);AssetDatabase.AddObjectToAsset(fallback.material,fallback);foreach(var atlas in fallback.atlasTextures)AssetDatabase.AddObjectToAsset(atlas,fallback);}
 fallback.TryAddCharacters(chars,out string missing);File.AppendAllText(folder+"/polish.txt","Fallback missing="+missing+"\n");
 foreach(var guid in AssetDatabase.FindAssets("t:TMP_FontAsset",new[]{"Assets"})){var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));if(!font||font==fallback)continue;font.fallbackFontAssetTable??=new List<TMP_FontAsset>();if(!font.fallbackFontAssetTable.Contains(fallback))font.fallbackFontAssetTable.Add(fallback);EditorUtility.SetDirty(font);}
 var city=GameObject.Find("RadicalHigh Supplied City");if(city&&!city.GetComponent<RadicalHighStaticCityBatch>())city.AddComponent<RadicalHighStaticCityBatch>();
 // Use an actual gameplay capture as the level thumbnail.
 var screenshot=folder+"/grind-gameplay.png";if(File.Exists(screenshot)){const string preview="Assets/Source/Textures/Stages/RadicalHigh Preview.png";File.Copy(screenshot,preview,true);AssetDatabase.ImportAsset(preview);var importer=AssetImporter.GetAtPath(preview) as TextureImporter;importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.maxTextureSize=1024;importer.SaveAndReimport();var slot=AssetDatabase.LoadMainAssetAtPath("Assets/Source/Prefabs/Disclaimer/StageSlots/RadicalHigh.asset");var so=new SerializedObject(slot);so.FindProperty("image").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Sprite>(preview);so.ApplyModifiedPropertiesWithoutUndo();}
 AssetDatabase.SaveAssets();var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.AppendAllText(folder+"/polish.txt","Shared city static batching component integrated. Spanish glyph fallback appended without replacing existing typefaces.\n");
 }catch(Exception e){File.WriteAllText(folder+"/polish-error.txt",e.ToString());Debug.LogException(e);}}
}
