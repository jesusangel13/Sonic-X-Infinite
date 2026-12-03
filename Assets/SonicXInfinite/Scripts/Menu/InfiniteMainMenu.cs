using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using SurgeEngine.Source.Code.UI.Pages.Baseline;
namespace SonicXInfinite.Menu {
public sealed class InfiniteMainMenu : MonoBehaviour {
 public PageController pages; public Page main,stages,options,credits;
 public CanvasGroup transition;public Image dimensionFlash,subpageShade;public Image logo;public Button playButton,continueButton;
 public TMPro.TMP_Text inputHint;public AudioSource music;public AudioClip menuSong;public UnityEngine.Audio.AudioMixerGroup musicMixer;
 bool busy;float entered;
 public SurgeEngine.Source.Code.UI.MainMenu.StageSlotAsset[] episodeLevels;
 public void StartMenuMusic(){if(!music||!menuSong)return;music.clip=menuSong;music.outputAudioMixerGroup=musicMixer;music.loop=true;if(!music.isPlaying)music.Play();}
 void Start(){entered=Time.unscaledTime;if(Application.targetFrameRate<0||Application.targetFrameRate>120)Application.targetFrameRate=120;continueButton.interactable=false;if(music){music.playOnAwake=false;music.Stop();}if(episodes&&!episodes.IsPresenting)StartMenuMusic();}
 void Update(){if(Application.targetFrameRate<0||Application.targetFrameRate>120)Application.targetFrameRate=120;bool primary=pages.IsPageOnTop(main);if(subpageShade)subpageShade.color=new Color(.003f,.008f,.025f,primary?0:.88f);
 if(primary&&!busy&&music&&menuSong)music.volume=Mathf.MoveTowards(music.volume,1,Time.unscaledDeltaTime*2);
 if(logo){float t=Mathf.Clamp01((Time.unscaledTime-entered)/1.1f);logo.color=new Color(1,1,1,t);logo.rectTransform.localScale=Vector3.one*Mathf.Lerp(.94f,1,Mathf.SmoothStep(0,1,t));}
 if(inputHint){bool pad=Gamepad.current!=null && (Keyboard.current==null||Gamepad.current.lastUpdateTime>Keyboard.current.lastUpdateTime); string back="ESC";
#if UNITY_EDITOR
 back="TAB";
#endif
 inputHint.text=pad?(Gamepad.current is UnityEngine.InputSystem.DualShock.DualShockGamepad?"CRUZ  CONFIRMAR     CÍRCULO  VOLVER":"A  CONFIRMAR     B  VOLVER"):"ENTER  CONFIRMAR     "+back+"  VOLVER";}
 }
 SonicXInfinite.Episodes.EpisodePresentation episodes;
 public UnityEngine.Video.VideoClip segaSonicTeamVideo;
 public AudioClip segaSonicTeamAudio;
 void EnsureEpisodes(){if(episodes)return;episodes=new GameObject("Intro and episodes coordinator").AddComponent<SonicXInfinite.Episodes.EpisodePresentation>();episodes.introVideo=segaSonicTeamVideo;episodes.Initialize(this);}
 void OnEnable(){EnsureEpisodes();}
 public void Play(){if(!busy){EnsureEpisodes();episodes.Open();}}
 public void OpenSonicStages(){if(!busy)StartCoroutine(EnterStages());}
 IEnumerator EnterStages(){busy=true;transition.blocksRaycasts=true;float timer=0;float volume=music?music.volume:1;while(timer<.7f){timer+=Time.unscaledDeltaTime;float t=timer/.7f;transition.alpha=Mathf.Sin(t*Mathf.PI);dimensionFlash.color=Color.Lerp(new Color(.004f,.018f,.08f,.9f),new Color(.12f,.004f,.05f,.95f),t);if(music)music.volume=volume*(1-t);yield return null;}pages.Push(stages);transition.alpha=0;transition.blocksRaycasts=false;busy=false;}
 public void Options(){if(!busy)pages.Push(options);}
 public void Credits(){if(!busy){foreach(var label in credits.GetComponentsInChildren<TMPro.TMP_Text>(true))if(label.text.Contains("Motor:")&&!label.text.Contains("Proyecto fan independiente"))label.text="Motor: Surge Engine\n\n"+SonicXInfinite.Episodes.EpisodePresentation.Attribution;pages.Push(credits);}}
 public void Back(){pages.Pop();if(music&&menuSong&&pages.IsPageOnTop(main))music.volume=1;}
 public void Quit(){
#if UNITY_EDITOR
 UnityEditor.EditorApplication.isPlaying=false;
#else
 Application.Quit();
#endif
 }
 void OnDestroy(){if(music)music.Stop();if(episodes)Destroy(episodes.gameObject);}
}
}



