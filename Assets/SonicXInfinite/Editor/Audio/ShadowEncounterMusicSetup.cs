using System;
using System.IO;
using System.Linq;
using SirLancelotShadow.Boss;
using SonicXInfinite.Audio;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Stage = SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;

[InitializeOnLoad]
public static class ShadowEncounterMusicSetup
{
    public const string Report = "Backups/ShadowMusic_20261109";
    public const string Scene = "Assets/Source/Scenes/Stages/radicalHigh.unity";
    public const string Track = "Assets/SonicXInfinite/Audio/Music/ShadowEncounter/Its_Terror_Time_Again_MV.mp3";

    static ShadowEncounterMusicSetup() { EditorApplication.update += Tick; }

    static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
            EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Report + "/setup.request")) return;
        try
        {
            File.Delete(Report + "/setup.request");
            Build();
            File.WriteAllText(Report + "/setup.done", "OK");
        }
        catch (Exception exception)
        {
            File.WriteAllText(Report + "/setup.done", exception.ToString());
            Debug.LogException(exception);
        }
    }

    [MenuItem("Sir Lancelot/Audio/Configurar música autorizada del encuentro")]
    public static void Build()
    {
        if (Application.isPlaying || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Guardar la escena actual antes de configurar la música.");

        AssetDatabase.ImportAsset(Track, ImportAssetOptions.ForceSynchronousImport);
        var importer = (AudioImporter)AssetImporter.GetAtPath(Track);
        var settings = importer.defaultSampleSettings;
        settings.loadType = AudioClipLoadType.Streaming;
        settings.compressionFormat = AudioCompressionFormat.Vorbis;
        settings.quality = .9f;
        settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
        settings.preloadAudioData = true;
        importer.defaultSampleSettings = settings;
        importer.loadInBackground = true;
        importer.SaveAndReimport();
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Track);
        if (!clip || clip.length < 1) throw new InvalidOperationException("El MP3 no se importó como AudioClip válido.");

        EditorSceneManager.OpenScene(Scene);
        var boss = UnityEngine.Object.FindAnyObjectByType<LancelotBossEncounter>();
        if (!boss) throw new InvalidOperationException("No se encontró el encuentro original de Sir Lancelot.");
        var music = boss.GetComponent<LancelotEncounterMusic>();
        if (!music) music = boss.gameObject.AddComponent<LancelotEncounterMusic>();
        var child = boss.transform.Find("Música especial — Shadow");
        if (!child)
        {
            child = new GameObject("Música especial — Shadow").transform;
            child.SetParent(boss.transform, false);
        }
        var source = child.GetComponent<AudioSource>();
        if (!source) source = child.gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.playOnAwake = false;
        source.loop = true;
        source.volume = 0;
        source.spatialBlend = 0;
        source.ignoreListenerPause = true;
        source.priority = 32;
        var mixer = Resources.Load<AudioMixer>("Audio/RadicalHighMix");
        source.outputAudioMixerGroup = mixer ? mixer.FindMatchingGroups("Music").FirstOrDefault() : null;
        if (!source.outputAudioMixerGroup) throw new InvalidOperationException("No se encontró el grupo Music del mezclador original.");
        music.encounter = boss;
        music.battleSource = source;
        music.stageMusic = UnityEngine.Object.FindObjectsByType<RadicalHighStageMusic>(FindObjectsSortMode.None)
            .Where(item => item.gameObject.scene == boss.gameObject.scene).ToArray();
        var stage = UnityEngine.Object.FindAnyObjectByType<Stage>();
        music.stageEmitter = stage ? stage.BackgroundMusicEmitter : null;
        music.battleVolume = .55f;
        music.stageFadeSeconds = .8f;
        music.battleFadeSeconds = .3f;
        boss.encounterMusic = music;
        EditorUtility.SetDirty(boss);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        File.WriteAllText(Report + "/configuration.txt",
            $"Clip={clip.name}\nLength={clip.length:F3}s\nChannels={clip.channels}\nFrequency={clip.frequency}\n" +
            $"StageSources={music.stageMusic.Length}\nFMODEmitter={(music.stageEmitter ? music.stageEmitter.name : "none")}\n" +
            $"Mixer={source.outputAudioMixerGroup.name}\nVolume={music.battleVolume}\nLoop={source.loop}\n");
    }
}
