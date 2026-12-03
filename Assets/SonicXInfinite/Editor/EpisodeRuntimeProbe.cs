using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;
[InitializeOnLoad]
public static class EpisodeRuntimeProbe
{
 static double next;
 static int captures;
 static EpisodeRuntimeProbe(){EditorApplication.update+=Tick;}
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+1;
 var menu=Object.FindAnyObjectByType<SonicXInfinite.Menu.InfiniteMainMenu>();if(menu&&menu.music){var intro=Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);bool presenting=System.Array.Exists(intro,c=>c.name=="Attribution introduction");File.AppendAllText("Backups/MenuMusic_20261108/playback.txt",$"intro={presenting} playing={menu.music.isPlaying} loop={menu.music.loop} clip={menu.music.clip?.name} time={(menu.music.clip?menu.music.time:0)}\n");}
 foreach(var p in Object.FindObjectsByType<VideoPlayer>(FindObjectsSortMode.None))File.AppendAllText("Backups/IntroEpisodes_20261108/video-probe.txt",$"time={Time.unscaledTime} prepared={p.isPrepared} playing={p.isPlaying} frame={p.frame} size={p.width}x{p.height}\n");
 foreach(var r in Object.FindObjectsByType<UnityEngine.UI.RawImage>(FindObjectsSortMode.None))if(r.name.Contains("compatibility")){File.AppendAllText("Backups/IntroEpisodes_20261108/frames-probe.txt",$"time={Time.realtimeSinceStartup} rect={r.rectTransform.rect} texture={r.texture?.width}x{r.texture?.height} color={r.color}\n");if(captures<10)ScreenCapture.CaptureScreenshot(Path.GetFullPath("Backups/IntroEpisodes_20261108/intro-game-"+(captures++)+".png"));}
 }
}

