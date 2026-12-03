using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
[InitializeOnLoad]
public static class EpisodePresentationPreview
{
    static EpisodePresentationPreview(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool("EpisodePreviewRestore",false)){EditorSettings.enterPlayModeOptionsEnabled=SessionState.GetBool("EpisodePreviewOptions",false);SessionState.SetBool("EpisodePreviewRestore",false);}};}
    static void Tick()
    {
        const string videoRequest="Backups/IntroEpisodes_20261108/video.request";
        if(!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&!EditorApplication.isPlayingOrWillChangePlaymode&&File.Exists(videoRequest))
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.path!="Assets/SonicXInfinite/Scenes/MainMenu/SonicXInfinite_MainMenu.unity"||scene.isDirty)return;
            var menu=UnityEngine.Object.FindAnyObjectByType<SonicXInfinite.Menu.InfiniteMainMenu>();
            var clip=AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>("Assets/SonicXInfinite/Videos/SEGA_SonicTeam_Compatible.ogv");
            if(!menu||!clip)return;
            menu.menuSong=AssetDatabase.LoadAssetAtPath<UnityEngine.AudioClip>("Assets/SonicXInfinite/Audio/Menu_Extra_Slowed.mp3");
            if(menu.music){menu.music.playOnAwake=false;menu.music.loop=true;}
            menu.segaSonicTeamAudio=AssetDatabase.LoadAssetAtPath<UnityEngine.AudioClip>("Assets/SonicXInfinite/Videos/SEGA_SonicTeam_Audio.wav");
            menu.episodeLevels=new[]{AssetDatabase.LoadAssetAtPath<SurgeEngine.Source.Code.UI.MainMenu.StageSlotAsset>("Assets/Source/Prefabs/Disclaimer/StageSlots/RadicalHigh.asset"),AssetDatabase.LoadAssetAtPath<SurgeEngine.Source.Code.UI.MainMenu.StageSlotAsset>("Assets/Source/Prefabs/Disclaimer/StageSlots/WindmillIsle_Act1.asset"),AssetDatabase.LoadAssetAtPath<SurgeEngine.Source.Code.UI.MainMenu.StageSlotAsset>("Assets/Source/Prefabs/Disclaimer/StageSlots/WindmillIsle_Act4.asset")};
            menu.segaSonicTeamVideo=clip;EditorUtility.SetDirty(menu);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            File.Delete(videoRequest);File.WriteAllText("Backups/IntroEpisodes_20261108/video-assigned.txt","Original user video assigned and menu scene saved.");
        }
        const string request="Backups/IntroEpisodes_20261108/preview.request";
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(request))return;
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)return;
        try{File.Delete(request);}catch(IOException){return;}
        EditorSceneManager.OpenScene("Assets/SonicXInfinite/Scenes/MainMenu/SonicXInfinite_MainMenu.unity");
        // A fresh scene/domain is required to validate native menu Awake state.
        SessionState.SetBool("EpisodePreviewOptions",EditorSettings.enterPlayModeOptionsEnabled);
        SessionState.SetBool("EpisodePreviewRestore",true);
        EditorSettings.enterPlayModeOptionsEnabled=false;
        EditorApplication.isPlaying=true;
    }
}


