using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using SonicXInfinite.Wyvern;
using SurgeEngine.Source.Code.Core.Character.HUD;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class WyvernRevisionTools
{
    const string Log="Logs/WyvernRevision_20261201/";
    static WyvernRevisionTools(){EditorApplication.update+=Tick;}
    static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(File.Exists(Log+"apply.request")&&!EditorApplication.isPlayingOrWillChangePlaymode){File.Delete(Log+"apply.request");try{Apply();}catch(Exception e){File.WriteAllText(Log+"error.txt",e.ToString());Debug.LogException(e);}}
        if(File.Exists(Log+"test.request")&&EditorApplication.isPlaying){File.Delete(Log+"test.request");var b=Object.FindFirstObjectByType<WyvernBattleManager>();if(b)b.gameObject.AddComponent<WyvernRevisionCheck>().battle=b;}
    }
    [MenuItem("Tools/Sonic X Infinite/Wyvern/Aplicar HUD y combate revisados")]
    public static void Apply()
    {
        var current=EditorSceneManager.GetActiveScene();var scene=current.path==WyvernArenaBuilder.ScenePath?current:EditorSceneManager.OpenScene(WyvernArenaBuilder.ScenePath,current.isDirty?OpenSceneMode.Additive:OpenSceneMode.Single);EditorSceneManager.SetActiveScene(scene);
        var b=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WyvernBattleManager>(true)).First();
        foreach(var old in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WyvernSurgeHUD>(true)).ToArray())Object.DestroyImmediate(old.gameObject);
        var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/UI/StageHUD/HUD.prefab"));go.name="HUD original Surge — adaptación Wyvern";go.SetActive(false);
        var original=go.GetComponentInChildren<CharacterStageHUD>(true);if(!original)throw new Exception("HUD original sin CharacterStageHUD");var serialized=new SerializedObject(original);
        T Ref<T>(SerializedObject so,string field) where T:Object=>so.FindProperty(field)?.objectReferenceValue as T;
        var bridge=go.AddComponent<WyvernSurgeHUD>();bridge.battle=b;bridge.timeText=Ref<TMPro.TMP_Text>(serialized,"timeBar");bridge.scoreText=Ref<TMPro.TMP_Text>(serialized,"scoreBar");bridge.ringText=Ref<TMPro.TMP_Text>(serialized,"ringCountText");var boost=Ref<BoostBarController>(serialized,"boostBarController");if(boost){var so=new SerializedObject(boost);bridge.boostFill=Ref<Image>(so,"boostFill");bridge.boostFill2=Ref<Image>(so,"boostFill2");}
        var selected=new Transform[]{bridge.timeText.transform,bridge.scoreText.transform,bridge.ringText.transform,boost?boost.transform:bridge.ringText.transform,Ref<Image>(serialized,"ringCounter").transform};
        foreach(Transform child in go.transform)if(!selected.Any(t=>t==child||t.IsChildOf(child)))child.gameObject.SetActive(false);
        foreach(var script in go.GetComponentsInChildren<MonoBehaviour>(true))if(script&&script!=bridge&&!(script is UnityEngine.UI.Graphic)&&!(script is CanvasScaler)&&!(script is UnityEngine.UI.Mask)&&!(script is RectMask2D)&&!(script is LayoutGroup)&&!(script is ContentSizeFitter)&&!(script is LayoutElement))Object.DestroyImmediate(script);
        foreach(var a in go.GetComponentsInChildren<Animator>(true))a.enabled=false;foreach(var group in go.GetComponentsInChildren<CanvasGroup>(true)){group.alpha=1;group.blocksRaycasts=false;}
        foreach(var c in go.GetComponentsInChildren<Canvas>(true)){c.renderMode=RenderMode.ScreenSpaceOverlay;c.worldCamera=null;}
        foreach(var g in go.GetComponentsInChildren<Graphic>(true))g.raycastTarget=false;
        go.SetActive(true);
        var combo=b.config.Get(SuperSkill.Combo);combo.windup=.10f;combo.window=.18f;combo.recovery=.10f;combo.cooldown=.34f;EditorUtility.SetDirty(b.config);
        // Keep all native clips, and guarantee both original punch states are available.
        foreach(var animator in b.visuals.animators){var controller=animator.runtimeAnimatorController as AnimatorController;foreach(string name in new[]{"combo_punch01","combo_punch02","parry_fly"})if(!controller.layers[0].stateMachine.states.Any(s=>s.state.name==name))throw new Exception("Clip requerido no disponible: "+name);}
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllText(Log+"applied.txt","HUD original copiado a la arena; controladores inyectados sustituidos solo en la copia. Tiempo, puntuación, anillos y Boost conectados.\n"+string.Join("\n",go.GetComponentsInChildren<Transform>(true).Select(t=>t.name)));
    }
}
