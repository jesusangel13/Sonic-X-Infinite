using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;
using SonicXInfinite.Menu;

namespace SonicXInfinite.Episodes
{
    // Presentation only: campaign saves remain owned by Surge Engine.
    public sealed class EpisodePresentation : MonoBehaviour
    {
        public const string Attribution = "SONIC X INFINITE: LA LOCURA INFINITA\n\nProyecto fan independiente y sin fines de lucro.\nLos personajes, marcas y elementos oficiales de Sonic the Hedgehog pertenecen a SEGA.\nEste proyecto no está afiliado, patrocinado ni aprobado por SEGA o Sonic Team.";
        static bool introduced;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession(){introduced=false;}
        public VideoClip introVideo;
        InfiniteMainMenu menu;
        CanvasGroup overlay;
        RectTransform left, right;
        TMP_Text title, status;
        Button start;
        bool showing, intro, infinite;
        bool levels;int levelIndex;
        float blend;
        CanvasGroup mainGroup;
        float mainAlpha;
        MenuWallpaperMotion wallpaper;
        public bool IsPresenting => intro||showing;
        public void Initialize(InfiniteMainMenu owner)
        {
            menu=owner;
            mainGroup=owner.main.GetComponent<CanvasGroup>();
            wallpaper=FindAnyObjectByType<MenuWallpaperMotion>();
            if(!introduced)StartCoroutine(Introduction());
        }
        CanvasGroup Layer(string name)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(CanvasGroup));
            // A screen overlay must be a root canvas; nesting it under the menu page
            // inherits that page's animated scale and collapses its layout.
            var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=150;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
            return go.GetComponent<CanvasGroup>();
        }
        RectTransform Box(Transform parent,string name,Color color,Vector2 min,Vector2 max)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=rect.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=color;return rect;
        }
        TMP_Text Text(Transform parent,string text,int size,Vector2 min,Vector2 max)
        {
            var go=new GameObject(text,typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=new Vector2(35,20);rect.offsetMax=new Vector2(-35,-20);
            var label=go.GetComponent<TMP_Text>();label.text=text;label.fontSize=size;label.alignment=TextAlignmentOptions.Center;label.color=Color.white;return label;
        }
        Button Button(Transform parent,string label,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
        {
            var rect=Box(parent,label,new Color(.04f,.06f,.12f,.94f),min,max);var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=rect.GetComponent<Image>();button.onClick.AddListener(action);Text(rect,label,26,Vector2.zero,Vector2.one);return button;
        }
        IEnumerator Introduction()
        {
            introduced=true;intro=true;overlay=Layer("Attribution introduction");
            if(menu.music)menu.music.Stop();
            Box(overlay.transform,"Black",Color.black,Vector2.zero,Vector2.one);
            bool videoAdvanced=false;
            string framesFolder=Path.Combine(Application.streamingAssetsPath,"SonicXInfiniteIntro");
            if(File.Exists(Path.Combine(framesFolder,"frame_0001.jpg")))
            {
                var imageObject=new GameObject("Original video compatibility playback",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
                imageObject.transform.SetParent(overlay.transform,false);
                var rect=imageObject.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
                var aspect=imageObject.GetComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=16f/9f;
                var image=imageObject.GetComponent<RawImage>();var texture=new Texture2D(2,2,TextureFormat.RGB24,false);image.texture=texture;
                var audio=imageObject.AddComponent<AudioSource>();audio.playOnAwake=false;audio.clip=menu.segaSonicTeamAudio;audio.outputAudioMixerGroup=menu.musicMixer;
                float started=Time.realtimeSinceStartup;int previous=-1;int total=Directory.GetFiles(framesFolder,"frame_*.jpg").Length;
                if(audio.clip)audio.Play();
                while(true)
                {
                    int frame=Mathf.FloorToInt((Time.realtimeSinceStartup-started)*60)+1;if(frame>total)break;
                    if(frame!=previous){texture.LoadImage(File.ReadAllBytes(Path.Combine(framesFolder,"frame_"+frame.ToString("D4")+".jpg")));previous=frame;videoAdvanced=true;}
                    if((Keyboard.current?.anyKey.wasPressedThisFrame??false)||(Gamepad.current?.buttonSouth.wasPressedThisFrame??false))break;
                    yield return null;
                }
                audio.Stop();Destroy(imageObject);Destroy(texture);
            }
            else if(introVideo)
            {
                var screen=new GameObject("SEGA and Sonic Team video",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
                screen.transform.SetParent(overlay.transform,false);
                var screenRect=screen.GetComponent<RectTransform>();screenRect.anchorMin=Vector2.zero;screenRect.anchorMax=Vector2.one;screenRect.offsetMin=screenRect.offsetMax=Vector2.zero;
                var fit=screen.GetComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=(float)introVideo.width/Mathf.Max(1,introVideo.height);
                var texture=new RenderTexture(1920,1080,0);texture.Create();screen.GetComponent<RawImage>().texture=texture;
                var audio=screen.AddComponent<AudioSource>();audio.playOnAwake=false;audio.outputAudioMixerGroup=menu.musicMixer;audio.clip=menu.segaSonicTeamAudio;
                var player=screen.AddComponent<VideoPlayer>();player.playOnAwake=false;player.clip=introVideo;player.renderMode=VideoRenderMode.RenderTexture;player.targetTexture=texture;player.audioOutputMode=VideoAudioOutputMode.None;player.controlledAudioTrackCount=0;player.isLooping=false;player.waitForFirstFrame=true;
                bool ended=false;player.loopPointReached+=_=>ended=true;player.errorReceived+=(_,message)=>{Debug.LogWarning("Intro video: "+message);ended=true;};
                player.timeUpdateMode=VideoTimeUpdateMode.UnscaledGameTime;player.skipOnDrop=true;
                player.Prepare();float preparation=0;
                while(!player.isPrepared&&!ended&&preparation<10){preparation+=Time.unscaledDeltaTime;yield return null;}
                if(player.isPrepared){player.Play();if(audio.clip)audio.Play();}else ended=true;
                float duration=0;long lastFrame=-1;float stalled=0;
                while(!ended&&duration<(float)introVideo.length+2)
                {
                    duration+=Time.unscaledDeltaTime;
                    if(player.frame>5)videoAdvanced=true;
                    if(player.frame==lastFrame)stalled+=Time.unscaledDeltaTime;else{lastFrame=player.frame;stalled=0;}
                    if(stalled>4){Debug.LogWarning("Intro video stopped advancing; showing attribution fallback.");break;}
                    if((Keyboard.current?.anyKey.wasPressedThisFrame??false)||(Gamepad.current?.buttonSouth.wasPressedThisFrame??false))break;
                    yield return null;
                }
                player.Stop();player.targetTexture=null;Destroy(screen);texture.Release();Destroy(texture);
            }
            if(!videoAdvanced)
            {
                var fallback=Text(overlay.transform,"SEGA\n\nSonic the Hedgehog, sus personajes y marcas oficiales son propiedad de SEGA.",36,new Vector2(.1f,.2f),new Vector2(.9f,.8f));
                yield return new WaitForSecondsRealtime(1.8f);
                fallback.text="SONIC TEAM\n\nReconocimiento por su trabajo creativo y de desarrollo en la franquicia Sonic the Hedgehog.";
                yield return new WaitForSecondsRealtime(1.8f);Destroy(fallback.gameObject);
            }
            var credit=Text(overlay.transform,"",28,new Vector2(.05f,.77f),new Vector2(.95f,.95f));
            var word=Text(overlay.transform,"",100,new Vector2(.08f,.2f),new Vector2(.92f,.75f));
            string[] headings={"SEGA","SONIC TEAM",Attribution};
            string[] credits={"Sonic the Hedgehog, sus personajes y marcas oficiales son propiedad de SEGA.","Reconocimiento a Sonic Team por su trabajo creativo y de desarrollo en la franquicia Sonic the Hedgehog.",""};
            for(int i=2;i<3;i++)
            {
                word.text=headings[i];word.fontSize=i==2?32:100;credit.text=credits[i];
                float elapsed=0;
                while(elapsed<3.2f)
                {
                    elapsed+=Time.unscaledDeltaTime;overlay.alpha=Mathf.Min(Mathf.Clamp01(elapsed/.45f),Mathf.Clamp01((3.2f-elapsed)/.45f));
                    if((Keyboard.current?.anyKey.wasPressedThisFrame??false)||(Gamepad.current?.buttonSouth.wasPressedThisFrame??false)){elapsed=3.2f;i=3;}
                    yield return null;
                }
            }
            Destroy(overlay.gameObject);overlay=null;intro=false;
            menu.StartMenuMusic();
        }
        public void Open()
        {
            if(showing||intro)return;showing=true;infinite=false;blend=0;overlay=Layer("Episode selection");
            if(mainGroup){mainAlpha=mainGroup.alpha;mainGroup.alpha=0;mainGroup.interactable=false;mainGroup.blocksRaycasts=false;}
            left=Box(overlay.transform,"Sonic panel",new Color(.015f,.18f,.42f,.32f),Vector2.zero,new Vector2(.72f,1));
            right=Box(overlay.transform,"Infinite panel",new Color(.16f,.005f,.10f,.42f),new Vector2(.72f,0),Vector2.one);
            Text(left,"SONIC GENERATIONS",64,new Vector2(0,.7f),new Vector2(1,.95f));
            Text(right,"EPISODIO INFINITE",48,new Vector2(0,.7f),new Vector2(1,.95f));
            Button(left,"◀ SONIC",new Vector2(.05f,.4f),new Vector2(.5f,.55f),()=>Select(false));
            Button(right,"INFINITE ▶",new Vector2(.1f,.4f),new Vector2(.95f,.55f),()=>Select(true));
            title=Text(overlay.transform,"EPISODIO SONIC",46,new Vector2(.12f,.23f),new Vector2(.88f,.36f));
            status=Text(overlay.transform,"Selecciona una nueva partida",24,new Vector2(.1f,.17f),new Vector2(.9f,.24f));
            start=Button(overlay.transform,"NUEVA PARTIDA",new Vector2(.24f,.08f),new Vector2(.49f,.17f),Confirm);
            var resume=Button(overlay.transform,"CONTINUAR",new Vector2(.51f,.08f),new Vector2(.76f,.17f),()=>{});resume.interactable=false;
            Button(overlay.transform,"VOLVER",new Vector2(.02f,.02f),new Vector2(.18f,.1f),Close);
        }
        void Select(bool value){infinite=value;title.text=value?"EPISODIO INFINITE":"EPISODIO SONIC";status.text=value?"EN DESARROLLO":"Selecciona una nueva partida · Progreso de campaña todavía no disponible";start.interactable=!value;}
        void Confirm(){if(infinite){status.text="EPISODIO INFINITE · EN DESARROLLO · Aún no hay niveles jugables";return;}OpenLevels();}
        void OpenLevels()
        {
            Close();showing=true;levels=true;overlay=Layer("Sonic Generations level portals");
            if(mainGroup){mainAlpha=mainGroup.alpha;mainGroup.alpha=0;mainGroup.interactable=false;mainGroup.blocksRaycasts=false;}
            Box(overlay.transform,"Backdrop",new Color(.015f,.035f,.09f,.92f),Vector2.zero,Vector2.one);
            Text(overlay.transform,"SONIC GENERATIONS · ESCENARIOS",52,new Vector2(.05f,.78f),new Vector2(.95f,.96f));
            var slots=menu.episodeLevels;
            if(slots!=null)for(int i=0;i<slots.Length;i++)
            {
                if(!slots[i])continue;int index=i;float x=.05f+i*.29f;
                var card=Button(overlay.transform,slots[i].Name,new Vector2(x,.36f),new Vector2(x+.27f,.74f),()=>ChooseLevel(index));
                var picture=Box(card.transform,"Preview",Color.white,new Vector2(.04f,.27f),new Vector2(.96f,.96f)).GetComponent<Image>();picture.sprite=slots[i].Image;picture.preserveAspect=true;
                var nameLabel=card.GetComponentInChildren<TMP_Text>();nameLabel.rectTransform.anchorMax=new Vector2(1,.27f);nameLabel.fontSize=24;
            }
            title=Text(overlay.transform,"",32,new Vector2(.1f,.22f),new Vector2(.9f,.34f));
            status=Text(overlay.transform,"Crisis City · EN DESARROLLO · pendiente de validación completa",22,new Vector2(.1f,.16f),new Vector2(.9f,.24f));
            start=Button(overlay.transform,"JUGAR",new Vector2(.37f,.05f),new Vector2(.63f,.15f),LoadLevel);
            Button(overlay.transform,"REGRESAR",new Vector2(.05f,.05f),new Vector2(.27f,.15f),()=>{Close();Open();});
            ChooseLevel(0);
        }
        void ChooseLevel(int index){var slots=menu.episodeLevels;levelIndex=index;bool valid=slots!=null&&index>=0&&index<slots.Length&&slots[index];start.interactable=valid;if(valid)title.text=slots[index].Name+" · Escena real disponible";}
        void LoadLevel(){var slot=menu.episodeLevels[levelIndex];if(!slot)return;start.interactable=false;if(menu.music)menu.music.Stop();if(overlay)Destroy(overlay.gameObject);overlay=null;showing=false;slot.Load();}
        void Close(){if(overlay)Destroy(overlay.gameObject);showing=false;levels=false;overlay=null;if(mainGroup){mainGroup.alpha=mainAlpha;mainGroup.interactable=true;mainGroup.blocksRaycasts=true;}if(wallpaper)wallpaper.episodeFocus=-1;}
        void OnDestroy(){if(overlay)Destroy(overlay.gameObject);}
        void Update()
        {
            if(!showing)return;
            var key=Keyboard.current;var pad=Gamepad.current;
            if(levels){int count=menu.episodeLevels?.Length??0;if(count>0){if(key?.leftArrowKey.wasPressedThisFrame??false)ChooseLevel((levelIndex+count-1)%count);if(key?.rightArrowKey.wasPressedThisFrame??false)ChooseLevel((levelIndex+1)%count);if(key?.enterKey.wasPressedThisFrame??false)LoadLevel();}if(key?.escapeKey.wasPressedThisFrame??false){Close();Open();}return;}
            if((key?.leftArrowKey.wasPressedThisFrame??false)||(pad?.dpad.left.wasPressedThisFrame??false))Select(false);
            if((key?.rightArrowKey.wasPressedThisFrame??false)||(pad?.dpad.right.wasPressedThisFrame??false))Select(true);
            if((key?.escapeKey.wasPressedThisFrame??false)||(pad?.buttonEast.wasPressedThisFrame??false)){Close();return;}
            if((key?.enterKey.wasPressedThisFrame??false)||(pad?.buttonSouth.wasPressedThisFrame??false))Confirm();
            if(!showing)return;
            blend=Mathf.MoveTowards(blend,infinite?1:0,Time.unscaledDeltaTime/ .65f);float split=Mathf.Lerp(.72f,.28f,Mathf.SmoothStep(0,1,blend));left.anchorMax=new Vector2(split,1);right.anchorMin=new Vector2(split,0);
            if(wallpaper)wallpaper.episodeFocus=blend;
        }
    }
}
