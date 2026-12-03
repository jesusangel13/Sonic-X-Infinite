using System;
using System.IO;
using System.Linq;
using System.Reflection;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class RadicalHighExpansionValidation
{
    private const string Folder=RadicalHighExpansionBuilder.Reports;
    private static int phase;
    private static float start;
    private static CharacterBase player;
    private static RadicalHighTrafficAgent car;
    private static Vector3 carStart;
    private static int rings;
    private static bool attacked,limited;
    private static float peakFlash;
    private static bool heardThunder;
    private static Vector3 blimpStart,jetStart;
    private static int carSector;
    private static bool sawDrift;
    private static Quaternion crashRotation;
    private static float maxCrashRotation;
    private static bool enabled=File.Exists("Backups/RadicalHigh_20261014_before_repair/validation-enabled.request");
    static RadicalHighExpansionValidation(){EditorApplication.update+=Update;}
    private static void Log(string text)=>File.AppendAllText(Folder+"/systems-test-results.txt",DateTime.Now.ToString("T")+" "+text+"\n");
    private static void Update()
    {
        if(!enabled)return;
        if(!EditorApplication.isPlaying){phase=0;return;}
        if(EditorApplication.isPaused)return;
        if(phase==0&&!File.Exists(Folder+"/systems-test.request"))return;
        if(phase==0)
        {
            File.Delete(Folder+"/systems-test.request");player=Object.FindAnyObjectByType<CharacterBase>();if(!player)return;
            var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();var roads=director.roads;
            int index=Array.FindIndex(roads.sectors,s=>s.name.StartsWith("S04_"));
            var point=roads.sectors[index].Sample(45,out var direction);point+=Vector3.up;
            player.transform.SetPositionAndRotation(point,Quaternion.LookRotation(direction));player.Rigidbody.position=point;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();
            player.Kinematics.Normal=Vector3.up;player.StateMachine.SetState<FStateIdle>(true);Stage.Instance.Data.RingCount=80;rings=80;
            foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>())air.enabled=false;
            car=director.GetComponentsInChildren<RadicalHighTrafficAgent>(true).First(a=>a.police);
            carSector=Array.FindIndex(roads.sectors,s=>s.name.StartsWith("S03_"));car.Activate(roads,player,carSector,roads.sectors[carSector].Length-2,3);carStart=car.transform.position;sawDrift=false;
            typeof(RadicalHighTrafficAgent).GetField("speed",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(car,32f);
            Log("roadSectors="+roads.sectors.Length+" loopsExcluded="+roads.sectors.All(s=>!s.name.Contains("Loop")));
            typeof(RadicalHighEncounterDirector).GetField("nextAttack",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(director,0f);
            attacked=director.TryAttack(point+Vector3.up*15,false);limited=!director.TryAttack(point+Vector3.up*15,true);
            start=Time.time;phase=1;
            peakFlash=0;heardThunder=false;blimpStart=Object.FindAnyObjectByType<RadicalHighBlimp>().transform.position;jetStart=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet).transform.position;
        }
        var weather=Object.FindAnyObjectByType<RadicalHighStorm>();
        if(car&&car.gameObject.activeSelf)sawDrift|=car.Drifting;
        if(phase>=2&&car&&car.gameObject.activeSelf)maxCrashRotation=Mathf.Max(maxCrashRotation,Quaternion.Angle(crashRotation,car.transform.rotation));
        if(weather){peakFlash=Mathf.Max(peakFlash,weather.lightning.intensity);heardThunder|=weather.thunder.isPlaying;}
        if(phase==1&&Time.time-start>3)
        {
            Log($"pursuitDistance={Vector3.Distance(carStart,car.transform.position):F2} connectedRoadTransition={car.Sector!=carSector} drift={sawDrift} speed={car.Speed:F2} siren={car.siren.isPlaying} lights={car.redLight.enabled}/{car.blueLight.enabled} warnedAttack={attacked} simultaneousAttackBlocked={limited} damageRegistered={Stage.Instance.Data.RingCount<rings} rings={Stage.Instance.Data.RingCount}");
            crashRotation=car.transform.rotation;maxCrashRotation=0;car.Crash(Vector3.right);phase=2;
        }
        if(phase==2&&Time.time-start>3.5f)
        {
            Log($"controlledCrash={car.Crashed} physicalBody={!car.GetComponent<Rigidbody>().isKinematic} angularSpeed={car.GetComponent<Rigidbody>().angularVelocity.magnitude:F2} rotation={maxCrashRotation:F2}");phase=3;
        }
        if(phase==3&&Time.time-start>9)
        {
            Log("crashCleaned="+!car.gameObject.activeSelf+" maxTumble="+maxCrashRotation.ToString("F2"));
            var storm=Object.FindAnyObjectByType<RadicalHighStorm>();
            var blimp=Object.FindAnyObjectByType<RadicalHighBlimp>();var jets=Object.FindObjectsByType<RadicalHighAirEncounter>();
            Log($"rainParticles={storm.rain.particleCount} splashes={storm.splashes.particleCount} blimpActive={blimp&&blimp.isActiveAndEnabled} jetCount={jets.Count(a=>a.jet)}");
            player.StateMachine.GetState(out FBoost boost);boost.BoostEnergy=boost.MaxBoostEnergy-1;boost.Active=true;
            var sample=Object.Instantiate(Object.FindAnyObjectByType<RadicalHighEncounterDirector>().civilPrefab.gameObject,Vector3.one*-10000,Quaternion.identity);
            var damage=sample.GetComponent<RadicalHighDestructible>();damage.SetRecycling(true);damage.TakeDamage(player);float after=boost.BoostEnergy;damage.TakeDamage(player);
            Log($"rewardClamped={Mathf.Approximately(after,boost.MaxBoostEnergy)} rewardOnce={Mathf.Approximately(after,boost.BoostEnergy)} defeated={damage.IsDestroyed}");
            boost.Active=false;Object.Destroy(sample);phase=4;
            foreach(var air in jets)air.enabled=true;
        }
        if(phase==4&&Time.time-start>31)
        {
            var blimp=Object.FindAnyObjectByType<RadicalHighBlimp>();var jet=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet);
            Log($"lightningPeak={peakFlash:F2} thunderPlayed={heardThunder} blimpTravel={Vector3.Distance(blimpStart,blimp.transform.position):F2} jetTravel={Vector3.Distance(jetStart,jet.transform.position):F2} rainParticles={weather.rain.particleCount}");phase=0;
        }
    }
}
