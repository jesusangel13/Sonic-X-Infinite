using System;using UnityEngine;using UnityEngine.Animations;using UnityEngine.Playables;
namespace SonicXInfinite.Menu {
public sealed class MenuWallpaperMotion : MonoBehaviour {
 [Serializable]public struct FloatObject{public Transform target;public Vector3 position,euler;public float phase;public int kind;}
 public FloatObject[] floating;public Animator sonic;public AnimationClip running;public Camera wallpaperCamera;
 PlayableGraph graph;float started;Vector3 cameraStart;
 public float episodeFocus=-1;
 Quaternion cameraRotation;
 void OnEnable(){started=Time.unscaledTime;if(wallpaperCamera){cameraStart=wallpaperCamera.transform.position;cameraRotation=wallpaperCamera.transform.rotation;}
 if(sonic&&running){sonic.applyRootMotion=false;graph=PlayableGraph.Create("Menu — original Sonic run");graph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime);var p=AnimationClipPlayable.Create(graph,running);p.SetApplyFootIK(false);var output=AnimationPlayableOutput.Create(graph,"Sonic",sonic);output.SetSourcePlayable(p);graph.Play();}}
 void Update(){float t=Time.unscaledTime-started;float cycle=t*Mathf.PI*2/20;
 foreach(var f in floating){if(!f.target)continue;if(f.kind==0){f.target.localPosition=f.position+Vector3.up*(Mathf.Sin(cycle+f.phase)*.25f);f.target.localRotation=Quaternion.Euler(f.euler+new Vector3(t*7,t*5,t*9));}else if(f.kind==1){f.target.localPosition=f.position+Vector3.up*Mathf.Sin(cycle)*.35f;f.target.localRotation=Quaternion.Euler(f.euler+Vector3.up*t*18);}else{var p=f.position;p.z+=Mathf.Repeat(t*13+f.phase,40);f.target.localPosition=p;}}
 if(wallpaperCamera){if(episodeFocus<0){wallpaperCamera.transform.position=cameraStart+new Vector3(Mathf.Sin(cycle)*.08f,Mathf.Cos(cycle)*.035f,0);wallpaperCamera.transform.rotation=cameraRotation;}else{var focus=Vector3.Lerp(new Vector3(3.3f,3,.5f),new Vector3(3,7,14),episodeFocus);var eye=Vector3.Lerp(new Vector3(1,3,-12),new Vector3(0,8,0),episodeFocus);wallpaperCamera.transform.position=Vector3.Lerp(wallpaperCamera.transform.position,eye,Time.unscaledDeltaTime*5);wallpaperCamera.transform.rotation=Quaternion.Slerp(wallpaperCamera.transform.rotation,Quaternion.LookRotation(focus-wallpaperCamera.transform.position),Time.unscaledDeltaTime*5);}}
 }
 void OnDisable(){if(graph.IsValid())graph.Destroy();}
}
}

