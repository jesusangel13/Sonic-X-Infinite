using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Player;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class LoopDashPanelValidation
{
    const string Folder=LoopDashPanelAudit.Folder;
    static CharacterBase p;static RadicalLoopCamera[] loops;static RadicalLoopCamera loop;static DashPanel[] panels;
    static int test=-1,errors,phase,entryHits,exitHits,contactCount;static float start,maxAngle,maxSpeed;static bool reached,exited,cinematic,audio;
    static FMOD.Studio.EventDescription sound;
    static void Log(string s){File.AppendAllText(Folder+"/play-tests.txt",s+"\n");}
    static void Check(bool ok,string s){Log((ok?"PASS ":"FAIL ")+s);}
    static LoopDashPanelValidation(){EditorApplication.update+=Tick;Application.logMessageReceived+=OnLog;}
    static void OnLog(string s,string stack,LogType t){if(SessionState.GetBool("DashPanelTest",false)&&(t==LogType.Error||t==LogType.Exception)){errors++;Log("ERROR "+s);}}
    static void Contact(SurgeEngine.Source.Code.Gameplay.CommonObjects.StageObject o)
    {
        contactCount++;if(test<0||test>=6)return;
        if(o.transform.parent.name.Contains("Entrada"))entryHits++;else exitHits++;
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(!Application.isPlaying)
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&SessionState.GetBool("DashPanelCleanup",false))
            {SessionState.SetBool("DashPanelCleanup",false);SessionState.SetBool("DashPanelTest",false);Check(errors==0,"No new errors, including exit from Play Mode");File.WriteAllText(Folder+"/play.done","Complete; errors="+errors);}
            if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/play.request"))return;
            File.Delete(Folder+"/play.request");File.WriteAllText(Folder+"/play-tests.txt","");EditorSceneManager.OpenScene(LoopCameraAudit.Scene);
            test=-1;errors=0;SessionState.SetBool("DashPanelTest",true);EditorApplication.isPlaying=true;return;
        }
        if(!SessionState.GetBool("DashPanelTest",false))return;
        try
        {
            if(test==-1)
            {
                p=Object.FindAnyObjectByType<CharacterBase>();if(!p||p.Camera.StateMachine==null||Time.timeSinceLevelLoad<3)return;
                RadicalHighDiagnostics.SetValidation(false);
                foreach(var d in Object.FindObjectsByType<RadicalHighEncounterDirector>()){d.enabled=false;foreach(var car in d.Traffic)car.gameObject.SetActive(false);}
                foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;
                loops=Object.FindObjectsByType<RadicalLoopCamera>(FindObjectsSortMode.None).OrderBy(l=>l.name).ToArray();
                var root=GameObject.Find("Radical Highway — Loop Dash Panels");panels=root.GetComponentsInChildren<DashPanel>();
                Check(loops.Length==3&&root.transform.childCount==6&&panels.Length==30,"Three existing loops, six rows, thirty original panels");
                foreach(Transform row in root.transform)
                {
                    var rowPanels=row.GetComponentsInChildren<DashPanel>();Check(rowPanels.Length==5,row.name+" has exactly five panels");
                    bool aligned=true,original=true;
                    foreach(var panel in rowPanels)
                    {
                        var t=panel.transform;
                        aligned&=Physics.Raycast(t.position+t.up*2,-t.up,out var floor,4,1,QueryTriggerInteraction.Ignore)&&Mathf.Abs(Vector3.Dot(t.position-floor.point,t.up)-.03f)<.06f&&Vector3.Dot(t.up,floor.normal)>.99f;
                        original&=panel.GetComponent<PlaySoundOnContact>()&&panel.GetComponent<BoxCollider>().isTrigger&&panel.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterials.All(m=>m&&m.shader.isSupported));
                        panel.OnContact+=Contact;
                    }
                    for(int i=0;i<rowPanels.Length;i++)for(int j=i+1;j<rowPanels.Length;j++)aligned&=Vector3.Distance(rowPanels[i].transform.position,rowPanels[j].transform.position)>1.9f;
                    Check(aligned,row.name+" follows asphalt without overlapping panels");Check(original,row.name+" retains original materials, sound and triggers");
                }
                sound=FMODUnity.RuntimeManager.GetEventDescription("event:/CommonObjects/DashPanel");Check(sound.isValid(),"Original FMOD DashPanel event is valid");test=0;Begin();return;
            }
            if(test<6){Drive();return;}
            Seam();
        }
        catch(Exception e){Log("FAIL "+e);Finish();}
    }
    static void Reset(Vector3 at,Vector3 heading,float speed)
    {
        foreach(var l in loops)l.Release();p.Flags.Clear();p.Life.Load();p.Input.PlayerInput.enabled=true;p.Kinematics.IsKinematic=false;p.Rigidbody.isKinematic=false;
        p.transform.SetPositionAndRotation(at,Quaternion.LookRotation(heading));p.Rigidbody.position=at;p.Rigidbody.rotation=p.transform.rotation;
        p.Rigidbody.linearVelocity=heading*speed;p.Kinematics.Normal=Vector3.up;p.StateMachine.SetState<FStateAir>(true);
        p.Camera.StateMachine.ClearVolumes();p.Camera.StateMachine.SetDirection(heading,true);p.Camera.Load();
        if(p.StateMachine.GetState<FBoost>(out var b)){b.Active=false;b.BoostEnergy=b.MaxBoostEnergy;}
        p.Flags.AddFlag(FlagType.Autorun);p.Kinematics.SetInputDir(heading);Physics.SyncTransforms();
    }
    static void Begin()
    {
        loop=loops[test%3];var at=loop.Entry-loop.Heading*40;Physics.Raycast(at+Vector3.up*20,Vector3.down,out var floor,40,1,QueryTriggerInteraction.Ignore);
        Reset(floor.point+Vector3.up,loop.Heading,test>=3?65:22);start=Time.time;phase=entryHits=exitHits=0;reached=exited=cinematic=audio=false;maxAngle=maxSpeed=0;
    }
    static void Drive()
    {
        var k=p.Kinematics;var pos=p.Rigidbody.position;float a=Mathf.Atan2(Vector3.Dot(pos-loop.Entry,loop.Heading),loop.radius-(pos.y-loop.Entry.y));if(a<0)a+=2*Mathf.PI;if(!reached)a=0;float u=a/(2*Mathf.PI);
        var desired=loop.Entry+loop.Heading*(loop.radius*Mathf.Sin(a))+Vector3.up*(loop.radius*(1-Mathf.Cos(a)))+loop.Lateral*(22*u*u*(3-2*u));
        var direction=loop.Heading*(loop.radius*Mathf.Cos(a))+Vector3.up*(loop.radius*Mathf.Sin(a))+loop.Lateral*(22*6*u*(1-u)/(2*Mathf.PI));
        direction=direction.normalized+loop.Lateral*(Vector3.Dot(desired-pos,loop.Lateral)*.4f);
        if(exited)direction=loop.Heading+loop.Lateral*(Vector3.Dot(loop.Entry+loop.Lateral*22-pos,loop.Lateral)*.25f);
        k.SetInputDir(Vector3.ProjectOnPlane(direction,k.Normal).normalized);
        if(test>=3&&p.StateMachine.GetState<FBoost>(out var b)){b.BoostEnergy=b.MaxBoostEnergy;b.Active=true;}
        k.CheckForGroundWithDirection(out var hit,-k.Normal);reached|=hit.collider&&hit.collider.name.Contains(loop.name.Substring(0,3)+"_Loop_");
        if(reached&&a>5.8f&&Vector3.Dot(pos-loop.Entry,loop.Lateral)>17&&pos.y-loop.Entry.y<5)exited=true;
        maxAngle=Mathf.Max(maxAngle,k.Angle);maxSpeed=Mathf.Max(maxSpeed,k.Speed);cinematic|=loop.Active&&p.Camera.StateMachine.CurrentState is RadicalLoopPan;
        sound.getInstanceCount(out var instances);audio|=instances>0;
        if(phase==0&&(exited||Time.time-start>18||p.Life.IsDead)){phase=1;start=Time.time;}
        if(phase!=1||Time.time-start<1.5f)return;
        string label=loop.name+(test>=3?" Boost":" normal");
        Check(entryHits>0&&exitHits>0,label+" physically triggers entrance and exit panels ("+entryHits+"/"+exitHits+")");
        Check(reached&&exited&&maxAngle>165&&!p.Life.IsDead,label+" completes native loop; angle="+maxAngle.ToString("F1"));
        Check(cinematic&&!(p.Camera.StateMachine.CurrentState is RadicalLoopPan),label+" original cinematic activates and returns normally");
        Check(audio,label+" original FMOD sound creates playing instances");
        Check(maxSpeed<125&&Vector3.Dot(k.Velocity,loop.Heading)>5,label+" continues forward without accumulated impulses; peak="+maxSpeed.ToString("F1"));
        test++;if(test<6)Begin();else{phase=0;}
    }
    static void Seam()
    {
        var row=panels.Where(x=>x.transform.parent.name=="S02 — Entrada").OrderBy(x=>Vector3.Dot(x.transform.position,loops[0].Lateral)).ToArray();
        var forward=row[2].transform.forward;
        if(phase==0)
        {
            var at=(row[1].transform.position+row[2].transform.position)*.5f-forward*3+Vector3.up;
            Reset(at,forward,22);contactCount=0;maxSpeed=0;start=Time.time;phase=1;return;
        }
        p.Kinematics.SetInputDir(forward);maxSpeed=Mathf.Max(maxSpeed,p.Kinematics.Speed);if(Time.time-start<.65f)return;
        Check(contactCount>=1&&maxSpeed<=p.Config.topSpeed+.5f,"Physical lane seam cannot stack speed; contacts="+contactCount+" peak="+maxSpeed.ToString("F2"));
        // Idempotence of the actual unmodified panel method, even with consecutive contacts.
        row[1].OnEnter(p.GetComponent<Collider>(),p);float first=p.Kinematics.Speed;row[2].OnEnter(p.GetComponent<Collider>(),p);float second=p.Kinematics.Speed;
        Check(Mathf.Abs(first-second)<.01f,"Two neighboring original panels preserve the same speed ("+first+" / "+second+")");
        Finish();
    }
    static void Finish()
    {
        foreach(var panel in panels??Array.Empty<DashPanel>())if(panel)panel.OnContact-=Contact;
        foreach(var l in loops??Array.Empty<RadicalLoopCamera>())if(l)l.Release();
        SessionState.SetBool("DashPanelCleanup",true);EditorApplication.isPlaying=false;
    }
}
