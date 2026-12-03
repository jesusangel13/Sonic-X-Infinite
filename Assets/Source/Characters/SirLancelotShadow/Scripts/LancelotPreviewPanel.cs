using UnityEngine;
namespace SirLancelotShadow {
 // A standalone animation viewer, deliberately separate from Surge's player.
 public sealed class LancelotPreviewPanel : MonoBehaviour {
  public LancelotAppearance character;
  public LancelotAnimationLibrary library;
  public Camera previewCamera;
  public int selected;
  public bool pause,repeat=true,showPanel=true;
  [Range(.1f,2)] public float playbackSpeed=1;
  Vector2 scroll;
  GUIStyle title,heading,button,label,toggle,panelStyle;
  Texture2D panelTexture,buttonTexture,hoverTexture;
  float viewAngle=25;
  public void Play(int index){
   if(!character||!library||index<0||index>=library.entries.Length)return;
   selected=index;var e=library.entries[index];
   character.SetAppearance(e.wings,e.sword);
   character.animator.SetInteger("PreviewState",index);
   character.animator.SetTrigger("Play");
   character.animator.speed=pause?0:playbackSpeed;
  }
  void Start(){Play(selected);}
  void Update(){
   if(!character||!library||library.entries.Length==0)return;
   var a=character.animator;a.speed=pause?0:playbackSpeed;
   if(previewCamera){
    float scale=Mathf.Clamp(Screen.height/700f,.85f,1.6f);
    float left=showPanel?Mathf.Min(370*scale/Screen.width,.42f):0;
    previewCamera.rect=new Rect(left,0,1-left,1);
    var center=character.transform.position+Vector3.up*.85f;
    previewCamera.transform.position=center+Quaternion.Euler(-12,viewAngle,0)*Vector3.forward*5.3f;
    previewCamera.transform.LookAt(center);
    previewCamera.fieldOfView=Mathf.Lerp(previewCamera.fieldOfView,character.HasWings?46:29,Time.unscaledDeltaTime*8);
   }
   if(repeat&&!pause&&!a.IsInTransition(0)){
    var state=a.GetCurrentAnimatorStateInfo(0);var e=library.entries[selected];
    if(!e.loop&&state.normalizedTime>=1.08f&&state.IsName(e.statePath))a.CrossFadeInFixedTime(e.statePath,.16f,0,0);
   }
  }
  void OnGUI(){
   if(!showPanel||!character||!library)return;
   if(!panelTexture){
    Texture2D Solid(Color c){var t=new Texture2D(1,1){hideFlags=HideFlags.HideAndDontSave};t.SetPixel(0,0,c);t.Apply();return t;}
    panelTexture=Solid(new Color(.035f,.055f,.08f));buttonTexture=Solid(new Color(.14f,.2f,.28f));hoverTexture=Solid(new Color(.2f,.4f,.6f));
    label=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=true};
    title=new GUIStyle(label){fontSize=24,fontStyle=FontStyle.Bold};heading=new GUIStyle(label){fontSize=15,fontStyle=FontStyle.Bold};
    button=new GUIStyle(GUI.skin.button){fontSize=14,alignment=TextAnchor.MiddleLeft,wordWrap=true,padding=new RectOffset(9,7,6,6)};
    toggle=new GUIStyle(GUI.skin.toggle){fontSize=14};panelStyle=new GUIStyle(GUI.skin.box){padding=new RectOffset(12,12,10,10)};panelStyle.normal.background=panelTexture;
    button.normal.background=buttonTexture;button.hover.background=hoverTexture;button.active.background=hoverTexture;
   }
   foreach(var style in new[]{label,title,heading,button,toggle})foreach(var state in new[]{style.normal,style.hover,style.active,style.focused,style.onNormal,style.onHover,style.onActive,style.onFocused})state.textColor=Color.white;
   float scale=Mathf.Clamp(Screen.height/700f,.85f,1.6f);
   GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
   GUILayout.BeginArea(new Rect(20,20,330,Screen.height/scale-40),panelStyle);
   GUILayout.Space(8);GUILayout.Label("SIR LANCELOT",title);GUILayout.Label("Visor de animaciones originales",heading);
   GUILayout.Label("Un personaje · un Animator · cuatro apariencias",label);GUILayout.Space(10);
   GUILayout.BeginHorizontal();bool w=GUILayout.Toggle(character.HasWings,"Alas Doom",toggle);bool s=GUILayout.Toggle(character.HasSword,"Espada",toggle);GUILayout.EndHorizontal();
   if(w!=character.HasWings||s!=character.HasSword)character.SetAppearance(w,s);
   GUILayout.BeginHorizontal();pause=GUILayout.Toggle(pause,"Pausa",toggle);repeat=GUILayout.Toggle(repeat,"Repetir clip",toggle);GUILayout.EndHorizontal();
   GUILayout.Label("Velocidad: "+playbackSpeed.ToString("F2")+"×",label);playbackSpeed=GUILayout.HorizontalSlider(playbackSpeed,.1f,2);
   GUILayout.BeginHorizontal();if(GUILayout.Button("Frente"))viewAngle=0;if(GUILayout.Button("Perfil"))viewAngle=90;if(GUILayout.Button("Espalda"))viewAngle=180;GUILayout.EndHorizontal();
   GUILayout.Space(8);scroll=GUILayout.BeginScrollView(scroll);
   string category=null;
   for(int i=0;i<library.entries.Length;i++){
    var e=library.entries[i];if(category!=e.category){category=e.category;GUILayout.Space(9);GUILayout.Label(category,heading);}
    var old=GUI.backgroundColor;GUI.backgroundColor=i==selected?new Color(.35f,.7f,1):Color.white;
    if(GUILayout.Button(e.label,button,GUILayout.MinHeight(32)))Play(i);GUI.backgroundColor=old;
   }
   GUILayout.EndScrollView();GUILayout.Space(7);
   if(GUILayout.Button("Reiniciar animación",GUILayout.Height(28)))Play(selected);
   GUILayout.Label("La pose T es referencia de rig.\nNo se ha sustituido a Sonic ni su controlador.",label);
   GUILayout.EndArea();GUI.matrix=Matrix4x4.identity;
  }
  void OnDestroy(){foreach(var t in new[]{panelTexture,buttonTexture,hoverTexture})if(t){if(Application.isPlaying)Destroy(t);else DestroyImmediate(t);}}
 }
}
