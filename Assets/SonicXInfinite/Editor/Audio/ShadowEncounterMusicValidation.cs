using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SonicXInfinite.Audio;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.UI;
using Object = UnityEngine.Object;
using Stage = SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;

[InitializeOnLoad]
public static class ShadowEncounterMusicValidation
{
    const string Folder = ShadowEncounterMusicSetup.Report;
    static LancelotBossEncounter boss;
    static LancelotRaceController race;
    static LancelotEncounterMusic music;
    static CharacterBase player;
    static StringBuilder report;
    static bool armed;
    static int phase, failures, consoleErrors;
    static double began, wall;
    static float cursor;
    static string mode;
    static float[] waveform = new float[1024];
    static float peak;
    static ShadowEncounterMusicValidation() { EditorApplication.update += Tick; }
    static void Check(bool ok, string text)
    {
        report.AppendLine((ok ? "PASS " : "FAIL ") + text);
        if (!ok) failures++;
        File.WriteAllText(Folder + "/music-progress.txt", report.ToString());
    }
    static void Log(string message, string stack, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
        consoleErrors++;
        File.AppendAllText(Folder + "/music-console.txt", message + "\n" + stack + "\n");
    }
    static void Next(int value) { phase = value; began = EditorApplication.timeSinceStartup; }
    static void Place(float distance)
    {
        var position = race.route.Sample(distance, out var rotation) + rotation * new Vector3(-2.5f, 1, 0);
        player.Flags.AddFlag(new Flag(FlagType.Invincible, 3));
        player.enabled = false;
        player.Rigidbody.isKinematic = true;
        player.transform.SetPositionAndRotation(position, rotation);
        player.Rigidbody.position = position;
        player.Rigidbody.rotation = rotation;
        Physics.SyncTransforms();
    }
    static bool NormalSilent()
    {
        bool silent = music.stageMusic.All(item => !item || !item.GetComponent<AudioSource>().isPlaying);
        if (music.stageEmitter && music.stageEmitter.EventInstance.isValid())
        {
            music.stageEmitter.EventInstance.getPlaybackState(out var state);
            music.stageEmitter.EventInstance.getPaused(out bool paused);
            silent &= paused || state == FMOD.Studio.PLAYBACK_STATE.STOPPED;
        }
        return silent;
    }
    static void Finish()
    {
        Application.logMessageReceived -= Log;
        report.AppendLine($"ASSERTION_FAILURES {failures} CONSOLE_ERRORS {consoleErrors}");
        File.WriteAllText(Folder + "/music-tests-" + mode + ".txt", report.ToString());
        armed = false;
        EditorApplication.isPlaying = false;
    }
    static void Tick()
    {
        try
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (!Application.isPlaying)
            {
                if (armed) { Check(false, "Play Mode ended before validation completed"); Finish(); return; }
                if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Folder + "/play.request")) return;
                if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty) throw new Exception("Unsaved scene");
                EditorSceneManager.OpenScene(ShadowEncounterMusicSetup.Scene);
                EditorApplication.isPlaying = true;
                return;
            }
            if (!armed)
            {
                if (!File.Exists(Folder + "/play.request") || Time.timeSinceLevelLoad < 4) return;
                boss = Object.FindAnyObjectByType<LancelotBossEncounter>();
                if (!boss || !boss.Player) return;
                mode = File.ReadAllText(Folder + "/play.request").Trim();
                File.Delete(Folder + "/play.request");
                armed = true;
                failures = consoleErrors = 0; peak = 0;
                report = new StringBuilder("Actual Radical Highway Play Mode: audio lifecycle integration. Scripted placement isolates audio checks; not a full manual race.\n");
                Application.logMessageReceived += Log;
                wall = EditorApplication.timeSinceStartup;
                race = boss.race; player = boss.Player; music = boss.encounterMusic;
                Check(music && music.HasTrack && !music.Playing, "special track is assigned but silent before encounter");
                Check(music.stageMusic.Any(item => item && item.GetComponent<AudioSource>().isPlaying) ||
                      (music.stageEmitter && music.stageEmitter.IsPlaying()), "original stage music plays before encounter");
                Check(music.battleSource.loop && music.battleSource.outputAudioMixerGroup != null, "native Music mixer and automatic looping assigned");
                player.Load(); player.Life.Load(); Place(race.startDistance);
                Stage.Instance.Data.RingCount = 80; player.Rigidbody.isKinematic = false;
                boss.BeginEncounter();
                Next(0); return;
            }
            if (EditorApplication.timeSinceStartup - wall > 130) throw new Exception("Audio validation timeout");
            double age = EditorApplication.timeSinceStartup - began;
            if (boss && phase < 6 && race.Action != LancelotRaceAction.QTE) Place(Mathf.Max(race.startDistance, race.Progress - 8));
            if (music && music.Playing)
            {
                music.battleSource.GetOutputData(waveform, 0);
                foreach (float sample in waveform) peak = Mathf.Max(peak, Mathf.Abs(sample));
            }
            switch (phase)
            {
                case 0:
                    if (age < 4) return;
                    Check(music.Playing && music.Starts == 1 && Mathf.Abs(music.battleSource.volume - .55f) < .01f, "one balanced special track starts after intro fade");
                    Check(NormalSilent(), "original stage music is silent during encounter");
                    Check(peak > .00001f, "MP3 decoded to nonzero audio output; peak=" + peak);
                    music.battleSource.timeSamples = music.battleSource.clip.samples - music.battleSource.clip.frequency / 3;
                    Next(1); break;
                case 1:
                    if (age < 1.5) return;
                    Check(music.Playing && music.battleSource.time < 5 && music.Starts == 1, "natural end loops to beginning without a second Play call");
                    cursor = music.battleSource.time;
                    music.BeginEncounter(); music.BeginEncounter();
                    race.StartAction(LancelotRaceAction.Boost);
                    Next(2); break;
                case 2:
                    if (age < 2) return;
                    Check(music.Playing && music.Starts == 1 && music.battleSource.time > cursor, "Boost and repeated start requests do not restart track");
                    race.StartAction(LancelotRaceAction.Spears);
                    cursor = music.battleSource.time;
                    Next(3); break;
                case 3:
                    if (age < 2) return;
                    Check(music.Playing && music.Starts == 1 && music.battleSource.time > cursor, "Doom Spears animation does not restart music");
                    Place(race.route.Length - 90);
                    typeof(LancelotRaceController).GetProperty("PlayerProgress").SetValue(race, race.route.Length - 90);
                    typeof(LancelotRaceController).GetProperty("Progress").SetValue(race, race.route.Length - 75);
                    boss.transform.SetPositionAndRotation(race.route.Sample(race.route.Length - 75, out var rot) + rot * new Vector3(2.7f, .04f, 0), rot);
                    race.StartAction(LancelotRaceAction.Skating);
                    player.Rigidbody.isKinematic = false; race.Tick(.1f);
                    race.qte.secondsPerButton = 30;
                    Next(4); break;
                case 4:
                    if (age < 1) return;
                    Check(race.qte.Frozen && Time.timeScale == 0 && AudioListener.pause, "existing final QTE freezes world and effects");
                    cursor = music.battleSource.time;
                    Next(5); break;
                case 5:
                    if (age < 1) return;
                    Check(music.Playing && music.Starts == 1 && music.battleSource.time > cursor, "battle music continues through frozen QTE without restart");
                    if (mode == "success")
                    {
                        foreach (var button in race.qte.sequence.buttons.ToArray()) race.qte.Press(button.type);
                        race.Tick(0);
                    }
                    else race.ResolveQTE(false);
                    Next(6); break;
                case 6:
                    if (age < (mode == "success" ? 18 : 7)) return;
                    Check(!music.Playing && !music.Requested && NormalSilent(), "battle and original level songs stay silent after result");
                    Check(Time.timeScale == 1 && !AudioListener.pause, "QTE restores time and audio pause state");
                    if (mode == "success")
                    {
                        Check(boss.State == LancelotBossState.Complete && Object.FindAnyObjectByType<GoalRingScreen>(), "Sonic victory reaches original results screen without replacing its audio");
                        ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder + "/sonic-results.png"));
                        Finish();
                    }
                    else
                    {
                        Check(boss.State == LancelotBossState.GameOver, "Shadow victory reaches native special Game Over");
                        ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder + "/shadow-gameover.png"));
                        boss.Retry(); Next(7);
                    }
                    break;
                case 7:
                    if (age < 4) return;
                    Check(music.Playing && music.Starts == 2 && NormalSilent(), "retry starts exactly one fresh battle track with no normal-song leak");
                    Check(Object.FindObjectsByType<LancelotEncounterMusic>(FindObjectsSortMode.None).Length == 1, "retry creates no duplicate music owner");
                    boss.Leave(true); Next(8); break;
                case 8:
                    if (age < 5) return;
                    Check(!Object.FindAnyObjectByType<LancelotEncounterMusic>(), "leaving battle unloads music owner");
                    Check(!Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Any(s => s.isPlaying && s.clip && s.clip.name == "Its_Terror_Time_Again_MV"), "special track does not leak into main menu");
                    Finish(); break;
            }
        }
        catch (Exception exception)
        {
            if (report == null) report = new StringBuilder();
            failures++; report.AppendLine("EXCEPTION " + exception);
            if (race && race.qte) race.qte.Hide();
            Finish();
        }
    }
}



