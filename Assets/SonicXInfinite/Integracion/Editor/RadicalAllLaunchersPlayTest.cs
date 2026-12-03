using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
[InitializeOnLoad]
public static class RadicalAllLaunchersPlayTest
{
    const string Dir="Logs/RadicalReplacement_20261124/BridgeStart/AllLaunchers/";
    static bool active,ready,contact,launched;static int index;static float launchSpeed;static double began,until;
    static CharacterBase player;static StageObject[] targets;static StageObject current;
    static List<object> results=new List<object>();
    static RadicalAllLaunchersPlayTest()
    {
        EditorApplication.update+=Tick;
        ObjectEvents.OnObjectTriggered+=o=>{if(active&&o==current)contact=true;};
        Application.logMessageReceived+=(m,s,t)=>{if(active&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");};
    }
    static void Assigned(SurgeEngine.Source.Code.Core.StateMachine.Base.FState state)
    {
        if(active&&current&&(state is FStateSpring||state is FStateJumpPanel)){launched=true;launchSpeed=player.Rigidbody.linearVelocity.magnitude;}
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(File.Exists(Dir+"play.request"))
            {
                File.Delete(Dir+"play.request");
                if(SceneManager.GetActiveScene().path!="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity")throw new Exception("Wrong scene");
                active=true;ready=false;player=null;current=null;index=-1;began=EditorApplication.timeSinceStartup;results.Clear();File.WriteAllText(Dir+"errors.txt","");EditorApplication.isPlaying=true;
            }
            if(!active)return;
            if(EditorApplication.timeSinceStartup-began>80){Finish();return;}
            if(!EditorApplication.isPlaying)return;
            if(!player)player=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();
            if(!player||player.StateMachine.CurrentState==null)return;
            if(!ready)
            {
                if(Time.timeSinceLevelLoad<1)return;
                targets=UnityEngine.Object.FindObjectsByType<StageObject>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(o=>o is Spring||o is JumpPanelBase).OrderBy(o=>o.name).ToArray();
                if(targets.Length!=90)throw new Exception("Expected 90 native launchers, found "+targets.Length);
                player.StateMachine.OnStateAssign+=Assigned;ready=true;until=0;
                var group=SceneManager.GetActiveScene().GetRootGameObjects().First(g=>g.name=="Radical Highway — jugabilidad nativa");
                group.transform.Find("Cámaras").gameObject.SetActive(false);
                player.Camera.GetCamera().enabled=false;
            }
            if(EditorApplication.timeSinceStartup<until)return;
            if(current)results.Add(new{id=current.name,type=current.GetType().Name,active=current.gameObject.activeInHierarchy,contact,launched,launchSpeed,finite=!float.IsNaN(launchSpeed)&&!float.IsInfinity(launchSpeed)});
            index++;if(index>=targets.Length){Finish();return;}
            current=targets[index];contact=false;launched=false;launchSpeed=0;
            if(!current.gameObject.activeInHierarchy){until=0;return;}
            var approach=current.GetComponentInChildren<SonicXInfinite.Integracion.RadicalSpringApproach>();
            var trigger=approach?approach.GetComponent<Collider>():current.GetComponentsInChildren<Collider>().FirstOrDefault(c=>c.enabled&&c.isTrigger);
            if(!trigger)throw new Exception("No active trigger on "+current.name);
            player.StateMachine.SetState<FStateAir>(true);player.Kinematics.Normal=Vector3.up;
            player.Rigidbody.position=trigger.bounds.center;player.Rigidbody.linearVelocity=Vector3.zero;player.Rigidbody.angularVelocity=Vector3.zero;
            Physics.SyncTransforms();until=EditorApplication.timeSinceStartup+.3;
        }
        catch(Exception e){File.AppendAllText(Dir+"errors.txt",e+"\n");Finish();}
    }
    static void Finish()
    {
        if(player&&player.StateMachine!=null)player.StateMachine.OnStateAssign-=Assigned;
        File.WriteAllText(Dir+"results.json",JsonConvert.SerializeObject(results,Formatting.Indented));
        active=false;ready=false;current=null;EditorApplication.isPlaying=false;
    }
}
