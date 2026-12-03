using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Profiling;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class LoopCameraValidation
{
    static CharacterBase p;static RadicalLoopCamera[] loops;static RadicalLoopCamera loop;
    static int test=-1,phase,errors,samples,hidden,occluded,inside,roll,frames;static bool reached,exited,asc,top,desc;
    static float start,maxAngle,maxSpeed,maxStep,maxFovStep,minDistance;static Quaternion previousRotation;static float previousFov;
    static Vector3 previousPlayer;static StringBuilder telemetry;static int captures;
    static ProfilerRecorder panProfile;static long profileSum,profilePeak;static int profileSamples;static double driveWall;
    static int previewFrame,renderCameraCount;static float previewNext;
    const string Folder=LoopCameraAudit.Folder;
    static LoopCameraValidation(){EditorApplication.update+=Tick;Application.logMessageReceived+=OnLog;}
    static void Log(string s){File.AppendAllText(Folder+"/play-tests.txt",s+"\n");}
    static void Check(bool b,string s){Log((b?"PASS ":"FAIL ")+s);}
    static void OnLog(string s,string stack,LogType type){if((SessionState.GetBool("LoopCameraTest",false)||SessionState.GetBool("LoopCameraCleanup",false))&&(type==LogType.Exception||type==LogType.Error||s.Contains("Physics.ClosestPoint"))){errors++;Log("ERROR "+s);}}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(!Application.isPlaying)
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&SessionState.GetBool("LoopCameraCleanup",false))
            {
                SessionState.SetBool("LoopCameraCleanup",false);Check(errors==0,"Exit Play Mode without destroyed camera references");File.WriteAllText(Folder+"/play.done","Complete; errors="+errors);
            }
            if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/play.request"))return;
            SessionState.SetBool("LoopRecoveryOnly",File.ReadAllText(Folder+"/play.request").Contains("recovery-only"));
            File.Delete(Folder+"/play.request");File.WriteAllText(Folder+"/play-tests.txt","");
            EditorSceneManager.OpenScene(LoopCameraAudit.Scene);SessionState.SetBool("LoopCameraTest",true);test=-1;errors=0;phase=0;EditorApplication.isPlaying=true;return;
        }
        if(!SessionState.GetBool("LoopCameraTest",false))return;
        try
        {
            if(test==-1)
            {
                p=Object.FindAnyObjectByType<CharacterBase>();if(!p||!p.Camera||p.Camera.StateMachine==null||Time.timeSinceLevelLoad<3)return;
                RadicalHighDiagnostics.SetValidation(false);
                // Test fixture only: avoid unrelated encounters while driving each existing loop.
                foreach(var d in Object.FindObjectsByType<RadicalHighEncounterDirector>()){d.enabled=false;foreach(var car in d.Traffic)car.gameObject.SetActive(false);}
                foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;
                loops=Object.FindObjectsByType<RadicalLoopCamera>(FindObjectsSortMode.None).OrderBy(l=>l.name).ToArray();
                LoopCameraRenderProbe.Listen();
                Check(loops.Length==3,"All three existing loops have separate camera configurations");
                renderCameraCount=Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Count(c=>c.cameraType==CameraType.Game&&c.enabled&&c.gameObject.activeInHierarchy);
                Log("GAME CAMERAS "+string.Join(",",Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Where(c=>c.cameraType==CameraType.Game&&c.enabled&&c.gameObject.activeInHierarchy).Select(c=>c.name)));
                Check(p.Camera.GetCamera()&&p.Camera.GetCamera().isActiveAndEnabled,"Sonic retains his original active gameplay camera");
                Check(loops.All(l=>l.GetComponentsInChildren<Camera>(true).Length==0),"Loop setups contain no additional Camera components; existing auxiliary views preserved");
                test=SessionState.GetBool("LoopRecoveryOnly",false)?6:0;if(test==0)BeginDrive();return;
            }
            if(test<6){Drive();return;}
            Recovery();
        }
        catch(Exception e){Log("FAIL "+e);Finish();}
    }
    static void Reset(Vector3 at,Vector3 direction,float speed)
    {
        foreach(var l in loops)l.Release();
        p.Flags.Clear();p.Life.Load();p.Input.PlayerInput.enabled=true;p.Kinematics.IsKinematic=false;p.Rigidbody.isKinematic=false;
        p.transform.SetPositionAndRotation(at,Quaternion.LookRotation(direction));p.Rigidbody.position=at;p.Rigidbody.rotation=p.transform.rotation;
        p.Kinematics.Normal=Vector3.up;p.Rigidbody.linearVelocity=direction*speed;p.StateMachine.SetState<FStateAir>(true);
        p.Camera.StateMachine.ClearVolumes();p.Camera.StateMachine.SetDirection(direction,true);p.Camera.Load();
        if(p.StateMachine.GetState<FBoost>(out var boost)){boost.Active=false;boost.BoostEnergy=boost.MaxBoostEnergy;}
        Physics.SyncTransforms();
    }
    static void BeginDrive()
    {
        loop=loops[test%3];var approach=loop.Entry-loop.Heading*65;
        if(!Physics.Raycast(approach+Vector3.up*80,Vector3.down,out var floor,160,p.Config.castLayer,QueryTriggerInteraction.Ignore))throw new Exception("No real approach road: "+loop.name);
        Reset(floor.point+Vector3.up,loop.Heading,test>=3?65:43);
        p.Flags.AddFlag(FlagType.Autorun);p.Kinematics.SetInputDir(loop.Heading);
        reached=exited=asc=top=desc=false;maxAngle=maxSpeed=maxStep=maxFovStep=0;minDistance=999;samples=hidden=occluded=inside=roll=frames=captures=0;
        previousRotation=p.Camera.GetCameraTransform().rotation;previousFov=p.Camera.GetCamera().fieldOfView;previousPlayer=p.transform.position;
        if(panProfile.Valid)panProfile.Dispose();panProfile=ProfilerRecorder.StartNew(ProfilerCategory.Scripts,"RadicalHigh.LoopCamera.Pan",1);
        profileSum=profilePeak=profileSamples=0;driveWall=EditorApplication.timeSinceStartup;
        telemetry=new StringBuilder("time,x,y,z,cx,cy,cz,active,blend,visible,occluded,fov,speed\n");start=Time.time;phase=0;
        if(test==0){Directory.CreateDirectory(Folder+"/PreviewFrames");File.WriteAllText(Folder+"/PreviewFrames/times.csv","");previewFrame=0;previewNext=0;}
    }
    static void Drive()
    {
        if(test==0&&Time.time>=previewNext)
        {
            File.AppendAllText(Folder+"/PreviewFrames/times.csv",FormattableString.Invariant($"{previewFrame};{Time.unscaledTime:F4}\n"));
            ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder+"/PreviewFrames/"+(previewFrame++).ToString("D4")+".png"));previewNext=Time.time+.1f;
        }
        var k=p.Kinematics;var pos=p.Rigidbody.position;
        float a=Mathf.Atan2(Vector3.Dot(pos-loop.Entry,loop.Heading),loop.radius-(pos.y-loop.Entry.y));if(a<0)a+=Mathf.PI*2;
        if(!reached)a=0;float u=a/(Mathf.PI*2);
        Vector3 desired=loop.Entry+loop.Heading*(loop.radius*Mathf.Sin(a))+Vector3.up*(loop.radius*(1-Mathf.Cos(a)))+loop.Lateral*(22*u*u*(3-2*u));
        Vector3 direction=loop.Heading*(loop.radius*Mathf.Cos(a))+Vector3.up*(loop.radius*Mathf.Sin(a))+loop.Lateral*(22*6*u*(1-u)/(Mathf.PI*2));
        direction=direction.normalized+loop.Lateral*(Vector3.Dot(desired-pos,loop.Lateral)*.4f);
        k.SetInputDir(Vector3.ProjectOnPlane(direction,k.Normal).normalized);
        if(test>=3&&p.StateMachine.GetState<FBoost>(out var boost)){boost.BoostEnergy=boost.MaxBoostEnergy;boost.Active=true;}
        k.CheckForGroundWithDirection(out var floor,-k.Normal);
        reached|=floor.collider&&floor.collider.name.Contains(loop.name.Substring(0,3)+"_Loop_");
        if(reached&&a>5.8f&&Vector3.Dot(pos-loop.Entry,loop.Lateral)>17&&pos.y-loop.Entry.y<5)exited=true;
        maxAngle=Mathf.Max(maxAngle,k.Angle);maxSpeed=Mathf.Max(maxSpeed,k.Speed);frames++;
        var camera=p.Camera.GetCamera();var tr=camera.transform;var viewport=camera.WorldToViewportPoint(loop.Focus(p));
        bool visible=viewport.z>0&&viewport.x>0&&viewport.x<1&&viewport.y>0&&viewport.y<1;
        bool blocked=Physics.Linecast(tr.position,loop.Focus(p),out var hit,loop.obstructionMask,QueryTriggerInteraction.Ignore)&&Vector3.Distance(hit.point,loop.Focus(p))>2;
        if(loop.Active)
        {
            if(!asc&&a>1.1f&&a<2.2f){asc=true;Capture("ascenso");}
            if(!top&&a>2.8f&&a<3.6f){top=true;Capture("superior");}
            if(!desc&&a>4&&a<5.6f){desc=true;Capture("descenso");}
        }
        if(frames%3==0)telemetry.AppendLine(FormattableString.Invariant($"{Time.time-start:F3},{pos.x:F3},{pos.y:F3},{pos.z:F3},{tr.position.x:F3},{tr.position.y:F3},{tr.position.z:F3},{loop.Active},{p.Camera.StateMachine.BlendFactor:F3},{visible},{blocked},{camera.fieldOfView:F2},{k.Speed:F2}"));
        previousPlayer=pos;
        if(phase==0&&(exited||Time.time-start>15||p.Life.IsDead)){phase=1;start=Time.time;}
        if(phase!=1||Time.time-start<2)return;
        string name=loop.name+(test>=3?" Boost":" normal");
        Check(reached&&maxAngle>165&&exited,name+" native physics entered, traversed top and reached exit; angle="+maxAngle.ToString("F1")+" maxSpeed="+maxSpeed.ToString("F1"));
        Check(asc&&top&&desc&&samples>10,name+" exterior pan follows all three phases; samples="+samples);
        Check(hidden==0&&roll==0,name+" Sonic visible, camera never inverted; hidden="+hidden+" inverted="+roll);
        Check(inside==0&&occluded==0,name+" camera outside geometry and unobstructed; inside="+inside+" blocked="+occluded+" minDistance="+minDistance.ToString("F1"));
        Check(!loop.Active&&!(p.Camera.StateMachine.CurrentState is RadicalLoopPan),name+" smoothly returns to normal camera");
        Check(maxStep<60&&maxFovStep<6,name+" no abrupt rotation/FOV during loop; largest frame angle="+maxStep.ToString("F1")+" FOVstep="+maxFovStep.ToString("F2"));
        File.WriteAllText(Folder+"/drive-"+test+".csv",telemetry.ToString());
        Log(FormattableString.Invariant($"PROFILE {name}: pan samples={profileSamples}, mean={(profileSamples>0?profileSum/(double)profileSamples/1000000:0):F4}ms peak={profilePeak/1000000.0:F4}ms; Editor frames/s={frames/(EditorApplication.timeSinceStartup-driveWall):F1}; targetFrameRate={Application.targetFrameRate}"));
        test++;if(test<6)BeginDrive();else{phase=0;start=Time.time;}
    }
    static void Capture(string stage){ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder+"/"+loop.name.Substring(0,3)+(test>=3?"_boost_":"_normal_")+stage+".png"));captures++;}
    public static void ObserveRenderedFrame(Camera renderCamera)
    {
        if(!SessionState.GetBool("LoopCameraTest",false)||test<0||test>=6||!p||!loop)return;
        var camera=p.Camera.GetCamera();if(camera!=renderCamera)return;
        var tr=camera.transform;var focus=loop.Focus(p);
        if((loop.Active&&p.Camera.StateMachine.BlendFactor>.98f)||loop.Returning)
        {
            samples++;var v=camera.WorldToViewportPoint(focus);
            if(v.z<=0||v.x<=0||v.x>=1||v.y<=0||v.y>=1)hidden++;
            if(Physics.Linecast(tr.position,focus,out var hit,loop.obstructionMask,QueryTriggerInteraction.Ignore)&&Vector3.Distance(hit.point,focus)>2)occluded++;
            if(panProfile.Valid&&panProfile.LastValue>0){long ns=panProfile.LastValue;profileSum+=ns;profilePeak=Math.Max(profilePeak,ns);profileSamples++;}
            if(Physics.CheckSphere(tr.position,.25f,loop.obstructionMask,QueryTriggerInteraction.Ignore))
            {
                inside++;if(inside<=3)Log("COLLISION "+loop.name+" eye="+tr.position+" focus="+focus+" objects="+string.Join(",",Physics.OverlapSphere(tr.position,.25f,loop.obstructionMask,QueryTriggerInteraction.Ignore).Select(c=>c.name)));
            }
            if(Vector3.Dot(tr.up,Vector3.up)<0)roll++;
            minDistance=Mathf.Min(minDistance,Vector3.Distance(tr.position,p.transform.position));
            maxStep=Mathf.Max(maxStep,Quaternion.Angle(previousRotation,tr.rotation));
            maxFovStep=Mathf.Max(maxFovStep,Mathf.Abs(previousFov-camera.fieldOfView));
        }
        previousRotation=tr.rotation;previousFov=camera.fieldOfView;
    }
    static void Recovery()
    {
        loop=loops[(test-6)%3];
        if(phase==0)
        {
            Reset(loop.Entry-loop.Heading*12+Vector3.up, -loop.Heading,15);loop.Consider(p);
            Check(!loop.Active,loop.name+" wrong-way entry rejected");
            Reset(loop.Entry-loop.Heading*12+Vector3.up,loop.Heading,30);loop.Consider(p);
            Check(loop.Active,loop.name+" valid entry accepted");
            // Real lifecycle event; immediately restore after the camera has released.
            p.Life.OnDied?.Invoke(p);Check(!loop.Active&&p.Camera.StateMachine.Top!=loop.volume,loop.name+" death releases native volume");p.Life.Load();
            Reset(loop.Entry-loop.Heading*12+Vector3.up,loop.Heading,30);loop.Consider(p);
            var at=loop.Entry+loop.Lateral*100+Vector3.down*12;
            p.transform.position=at;p.Rigidbody.position=at;Physics.SyncTransforms();phase=1;start=Time.time;return;
        }
        if(phase==1&&Time.time-start>.15f)
        {
            Check(!loop.Active,loop.name+" leaving road/falling restores camera");
            // Each independent recovery test starts without the prior fall's re-entry cooldown.
            loop.gameObject.SetActive(false);loop.gameObject.SetActive(true);
            Reset(loop.Entry-loop.Heading*12+Vector3.up,loop.Heading,30);loop.Consider(p);
            Check(loop.Active,loop.name+" checkpoint fixture starts inside an active cinematic");
            p.Camera.StateMachine.ClearVolumes();p.Camera.Load();
            phase=2;start=Time.time;return;
        }
        if(phase==2&&Time.time-start>.75f)
        {
            Check(!loop.Active&&!(p.Camera.StateMachine.CurrentState is RadicalLoopPan),loop.name+" checkpoint camera reload removes stale ownership; active="+loop.Active+" state="+p.Camera.StateMachine.CurrentState.GetType().Name+" top="+p.Camera.StateMachine.Top?.name+" position="+p.transform.position+" entries="+loop.Entries);
            loop.gameObject.SetActive(false);loop.gameObject.SetActive(true);
            Reset(loop.Entry-loop.Heading*12+Vector3.up,loop.Heading,30);loop.Consider(p);loop.gameObject.SetActive(false);
            Check(!loop.Active&&p.Camera.StateMachine.Top!=loop.volume,loop.name+" disabling zone releases camera");loop.gameObject.SetActive(true);
            test++;phase=0;if(test>=9){Check(errors==0,"No new runtime errors ("+errors+")");Finish();}
        }
    }
    static void Finish()
    {
        Check(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Count(c=>c.cameraType==CameraType.Game&&c.enabled&&c.gameObject.activeInHierarchy)==renderCameraCount,"Loop cinematics introduce no competing active cameras");
        if(panProfile.Valid)panProfile.Dispose();
        foreach(var l in loops??Array.Empty<RadicalLoopCamera>())l.Release();
        SessionState.SetBool("LoopCameraCleanup",true);SessionState.SetBool("LoopCameraTest",false);EditorApplication.isPlaying=false;
    }
}
