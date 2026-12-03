using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class RadicalHighRevisionVFXPolish {
 const string Folder=RadicalHighRevisionAudit.Folder;static RadicalHighRevisionVFXPolish(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/vfx.request"))return;File.Delete(Folder+"/vfx.request");try{
 string dir="Assets/Source/Materials/Stages/RadicalHigh/";var tex=new Texture2D(128,64,TextureFormat.RGBA32,true){name="Volumetric Fire Surface",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear};for(int y=0;y<64;y++)for(int x=0;x<128;x++){float n=Mathf.PerlinNoise(x*.075f,y*.11f)*.7f+Mathf.PerlinNoise(x*.2f+20,y*.23f)*.3f;float hot=Mathf.Clamp01((n-.28f)*2);var color=Color.Lerp(new Color(.4f,.006f,0),new Color(1,.16f,.002f),hot);color=Color.Lerp(color,new Color(1,.9f,.2f),Mathf.Pow(hot,3));tex.SetPixel(x,y,color);}tex.Apply(true,false);var old=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"Volumetric Fire Surface.asset");if(old){EditorUtility.CopySerialized(tex,old);Object.DestroyImmediate(tex);tex=old;}else AssetDatabase.CreateAsset(tex,dir+"Volumetric Fire Surface.asset");var m=AssetDatabase.LoadAssetAtPath<Material>(dir+"Revision Volumetric Fire.mat");m.SetTexture("_BaseColorMap",tex);m.SetTexture("_EmissiveColorMap",tex);m.SetColor("_BaseColor",Color.white);m.SetColor("_EmissiveColor",Color.white*3);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);
 var fx=Object.FindAnyObjectByType<RadicalHighBuildingEvent>(FindObjectsInactive.Include);if(fx.core)Object.DestroyImmediate(fx.core.gameObject);fx.core=Object.Instantiate(fx.fire,fx.transform);fx.core.name="Nucleo caliente 3D";var main=fx.core.main;main.startSize=new ParticleSystem.MinMaxCurve(.8f,2.2f);main.startSpeed=1;main.startLifetime=new ParticleSystem.MinMaxCurve(.3f,.6f);main.maxParticles=8;main.duration=1;var em=fx.core.emission;em.rateOverTime=0;em.SetBursts(new[]{new ParticleSystem.Burst(0,8)});var mat=AssetDatabase.LoadAssetAtPath<Material>(dir+"Revision Fire Core.mat");if(!mat){mat=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(mat,dir+"Revision Fire Core.mat");}mat.SetColor("_BaseColor",new Color(1,.7f,.1f));mat.SetColor("_EmissiveColor",new Color(1,.8f,.15f)*6);HDMaterial.ValidateMaterial(mat);fx.core.GetComponent<Renderer>().sharedMaterial=mat;fx.core.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(fx.gameObject.scene);EditorSceneManager.SaveScene(fx.gameObject.scene);File.WriteAllText(Folder+"/vfx-polish.txt","3D outer fire uses mottled heat texture, separate eight-particle hot core; smoke fades through property block. No added light, physics body or collider.");}catch(Exception e){File.WriteAllText(Folder+"/vfx-error.txt",e.ToString());Debug.LogException(e);}}
}

