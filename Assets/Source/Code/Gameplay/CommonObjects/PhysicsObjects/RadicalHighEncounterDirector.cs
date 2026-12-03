using System.Collections.Generic;
using System.Linq;
using SurgeEngine.Source.Code.Core.Character.CameraSystem;
using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    public sealed class RadicalHighEncounterDirector : MonoBehaviour
    {
        [SerializeField] public RadicalHighRoadNetwork roads;
        [SerializeField] public RadicalHighTrafficAgent policePrefab,civilPrefab;
        [SerializeField] public RadicalHighImpactPool impacts;
        [SerializeField] public RadicalHighArcadeHazard hazardPrefab;
        [SerializeField] public int maxPolice=3,maxCivilians=2;
        private readonly List<RadicalHighTrafficAgent> traffic=new();
        private readonly List<RadicalHighArcadeHazard> hazards=new();
        private CharacterBase player;
        private Camera[] cameras;
        private Camera gameplayCamera;
        private float nextSpawn=.5f,nextAttack=10;
        public string SpawnStatus {get;private set;}
        private int policeSpawns,civilSpawns;
        private float nextAmbush=22;
        private RadicalHighAirEncounter[] airPool;
        private float[] nextAir;
        public int AmbushesPrepared{get;private set;}
        public bool TryPrepareAmbush()
        {
            if(!player||player.Life.IsDead||player.Kinematics.InAir||player.Kinematics.Angle>15)return false;
            int section=roads.Nearest(player.transform.position,out float along,out float error);
            if(section<0||error>4)return false;var road=roads.sectors[section];
            // Keep the optional jump/grind sector and short loop exits clear.
            float ahead=Mathf.Clamp(player.Kinematics.Speed*3.5f,100,180);
            if(road.name.StartsWith("S01_")||road.Length<240||along<40||along+ahead+50>road.Length)return false;
            var available=traffic.Where(c=>c.police&&!c.Crashed&&!c.IsAmbush&&(!c.gameObject.activeSelf||(!c.ChaseTarget&&!Visible(c.transform.position+Vector3.up)&&Vector3.Dot(c.transform.position-player.transform.position,player.transform.forward)<-35))).Take(2).ToArray();
            if(available.Length<2)return false;
            for(int i=0;i<2;i++)
            {
                var p=road.Sample(along+ahead+i*12,out var h)+Vector3.Cross(Vector3.up,h).normalized*3.6f;
                if(Visible(p+Vector3.up)||Physics.CheckBox(p+Vector3.up,new Vector3(1,.65f,2.5f),Quaternion.LookRotation(h),~0,QueryTriggerInteraction.Ignore))return false;
            }
            for(int i=0;i<2;i++){available[i].Activate(roads,player,section,along+ahead+i*12,3.6f);available[i].ConfigureAmbush(along+ahead+20+i*12,i==0);}
            AmbushesPrepared++;return true;
        }
        public CharacterBase Player=>player;
        public IReadOnlyList<RadicalHighTrafficAgent> Traffic=>traffic;
        public int PrimaryPoliceCount => traffic.Count(a=>a.police&&a.gameObject.activeSelf&&!a.Crashed&&!a.ChaseTarget);
        public int SecondaryPoliceCount => traffic.Count(a=>a.police&&a.gameObject.activeSelf&&!a.Crashed&&a.ChaseTarget);
        public int PrimaryQuota => Mathf.Clamp(maxPolice-1,1,3);
        private void MaintainPursuitGroups()
        {
            // Reserve two independent pursuers for Sonic. Reassign immediately when a
            // primary car is defeated, retires, or is lost before a loop.
            int primary=0;
            foreach(var car in traffic)
            {
                if(!car.police||!car.gameObject.activeSelf||car.Crashed)continue;
                if(car.ChaseTarget&&(!car.ChaseTarget.gameObject.activeSelf||car.ChaseTarget.Crashed))car.ChaseTarget=null;
                if(!car.ChaseTarget)primary++;
            }
            foreach(var car in traffic)
            {
                if(primary>=PrimaryQuota)break;
                if(car.police&&car.gameObject.activeSelf&&!car.Crashed&&car.ChaseTarget){car.ChaseTarget=null;primary++;}
            }
            var fugitive=traffic.FirstOrDefault(c=>!c.police&&c.gameObject.activeSelf&&!c.Crashed&&c.Fleeing);
            if(!fugitive)return;
            foreach(var car in traffic)
                if(primary>PrimaryQuota&&car.police&&car.gameObject.activeSelf&&!car.Crashed&&!car.ChaseTarget&&!car.IsAmbush){car.ChaseTarget=fugitive;primary--;}
        }
        private void Start()
        {
            player=FindAnyObjectByType<CharacterBase>();cameras=FindObjectsByType<Camera>();
            airPool=FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet).ToArray();nextAir=new float[airPool.Length];
            gameplayCamera=player.GetComponent<CharacterCamera>()?.GetCamera();
            foreach(var agent in FindObjectsByType<RadicalHighTrafficAgent>())
            {
                agent.enabled=true;agent.GetComponent<RadicalHighDestructible>().SetImpactPool(impacts);agent.GetComponent<RadicalHighDestructible>().SetRecycling(true);agent.gameObject.SetActive(false);traffic.Add(agent);
            }
            for(int i=0;i<maxPolice+maxCivilians;i++)
            {
                bool isPolice=i<maxPolice;int existing=0;foreach(var current in traffic)if(current.police==isPolice)existing++;
                if(existing>=(isPolice?maxPolice:maxCivilians))continue;
                var agent=Instantiate(isPolice?policePrefab:civilPrefab,transform);agent.name=(isPolice?"Police Pool ":"Civil Pool ")+i;
                agent.GetComponent<RadicalHighDestructible>().SetImpactPool(impacts);agent.GetComponent<RadicalHighDestructible>().SetRecycling(true);
                agent.gameObject.SetActive(false);traffic.Add(agent);
            }
            for(int i=0;i<4;i++){var hazard=Instantiate(hazardPrefab,transform);hazard.gameObject.SetActive(false);hazards.Add(hazard);}
        }
        public bool Visible(Vector3 point)
        {
            foreach(var camera in cameras)
            {
                if(!gameplayCamera)gameplayCamera=player.GetComponent<CharacterCamera>()?.GetCamera();
                if(!camera||!camera.isActiveAndEnabled||camera!=gameplayCamera)continue;
                var p=camera.WorldToViewportPoint(point);
                if(p.z>camera.nearClipPlane&&p.z<camera.farClipPlane&&p.x>-.15f&&p.x<1.15f&&p.y>-.15f&&p.y<1.15f
                   && !Physics.Linecast(camera.transform.position,point,out _,1,QueryTriggerInteraction.Ignore))return true;
            }
            return false;
        }
        private void Update()
        {
            if(!player)return;
            for(int i=0;i<airPool.Length;i++)
            {
                var air=airPool[i];if(!air||air.gameObject.activeSelf){nextAir[i]=Time.time+32;continue;}
                if(Time.time<nextAir[i]||player.Life.IsDead)continue;
                var spawn=player.transform.position-player.transform.forward*55+player.transform.right*air.flank*38+Vector3.up*24;
                if(Visible(spawn)||Physics.CheckSphere(spawn,7,1,QueryTriggerInteraction.Ignore))continue;
                air.transform.SetPositionAndRotation(spawn,Quaternion.LookRotation(Vector3.ProjectOnPlane(player.transform.forward,Vector3.up)));
                var body=air.GetComponent<Rigidbody>();if(body){body.position=spawn;body.rotation=air.transform.rotation;}
                air.gameObject.SetActive(true);if(air.engine)air.engine.Play();
            }
            MaintainPursuitGroups();
            if(Time.time>=nextAmbush&&player.Kinematics.Speed>18){nextAmbush=Time.time+(TryPrepareAmbush()?Random.Range(25,40):3);}
            foreach(var agent in traffic)
                if(agent.gameObject.activeSelf&&agent.Age>4&&!agent.Crashed&&!agent.IsAmbush&&agent.Speed<.5f&&!Visible(agent.transform.position)&&Vector3.Distance(agent.transform.position,player.transform.position)>25)
                    agent.gameObject.SetActive(false);
            if(Time.time<nextSpawn)return;nextSpawn=Time.time+.45f;
            if(player.Kinematics.InAir||player.Kinematics.Angle>40){SpawnStatus="waiting for grounded player";return;}
            if(!Physics.Raycast(player.transform.position+Vector3.up,Vector3.down,out var floor,4,1,QueryTriggerInteraction.Ignore)||floor.collider.name.Contains("Loop")){SpawnStatus="no valid asphalt below player";return;}
            int sector=roads.Nearest(player.transform.position,out float along,out float error);
            if(sector<0||error>4){SpawnStatus="outside road "+error;return;}
            int policeCount=traffic.Count(a=>a.police&&a.gameObject.activeSelf);
            var candidates=traffic.OrderBy(a=>policeCount<maxPolice?(a.police?0:1):(a.police?1:0)).ToArray();
            for(int i=0;i<candidates.Length;i++)
            {
                var agent=candidates[i];if(agent.gameObject.activeSelf)continue;
                int activePolice=0;foreach(var other in traffic)if(other.police&&other.gameObject.activeSelf)activePolice++;
                if(agent.police&&activePolice>=maxPolice)continue;
                if(!agent.police&&traffic.Count(a=>!a.police&&a.gameObject.activeSelf)>=maxCivilians)continue;
                var road=roads.sectors[sector];float start=0,lane=0;bool found=false;
                // Search a few safe positions behind Sonic, rather than repeatedly
                // rejecting one point occupied by the existing pursuit.
                for(int back=0;back<4&&!found;back++)
                for(int side=0;side<2&&!found;side++)
                {
                    float candidate=along-(agent.police?18+activePolice*10:45)-back*16;
                    if(candidate<6||candidate>road.Length-22)continue;
                    float candidateLane=((i+side)%2==0?1:-1)*3;
                    var point=road.Sample(candidate,out var heading)+Vector3.Cross(Vector3.up,heading).normalized*candidateLane;
                    if(Visible(point+Vector3.up)){SpawnStatus="visible candidate "+agent.name;continue;}
                    if(Physics.CheckBox(point+Vector3.up,new Vector3(.9f,.65f,2.4f),Quaternion.LookRotation(heading),~0,QueryTriggerInteraction.Ignore)){SpawnStatus="occupied candidate "+agent.name;continue;}
                    start=candidate;lane=candidateLane;found=true;
                }
                if(!found)continue;
                bool accident=agent.police&&++policeSpawns%5==0;
                agent.Activate(roads,player,sector,start,lane,accident);
                SpawnStatus="spawned "+agent.name;
                if(!agent.police)agent.SetFleeing(civilSpawns++%2==0);
                MaintainPursuitGroups();
                nextSpawn=Time.time+(activePolice<3?1.1f:4);break;
            }
        }
        public bool TryAttack(Vector3 origin,bool bomb,bool continuation=false)
        {
            // Aircraft events are environmental. This gameplay damage path is helicopter-only.
            if(bomb)return false;
            if(player && player.StateMachine.CurrentState is not SurgeEngine.Source.Code.Core.Character.States.FStateGround
                && player.StateMachine.CurrentState is not SurgeEngine.Source.Code.Core.Character.States.FStateIdle)return false;
            if(!player||(!continuation&&Time.time<nextAttack)||player.Life.IsDead||player.Kinematics.InAir||player.Kinematics.Angle>25)return false;
            if(!Physics.Raycast(player.transform.position+Vector3.up,Vector3.down,out var hit,5,1,QueryTriggerInteraction.Ignore)||hit.collider.name.Contains("Loop"))return false;
            foreach(var hazard in hazards)
            {
                if(hazard.gameObject.activeSelf)continue;
                hazard.Launch(origin,hit.point+Vector3.up*.08f,player,impacts,bomb);if(!continuation)nextAttack=Time.time+(bomb?14:7);return true;
            }
            return false;
        }
    }
}



