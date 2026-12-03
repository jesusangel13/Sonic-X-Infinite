using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    public sealed class RadicalHighStorm:MonoBehaviour
    {
        [SerializeField] public ParticleSystem rain,splashes;
        [SerializeField] public Light lightning;
        [SerializeField] public AudioSource thunder;
        [SerializeField,Range(0,1)] public float intensity=.7f;
        [SerializeField] public bool reducedFlashes;
        [SerializeField,Range(0,30)] public float flashIntensity=12;
        private CharacterBase player;
        private float nextFlash=18,flashUntil,thunderAt,nextSplash;
        private void Start()=>player=FindAnyObjectByType<CharacterBase>();
        private void Update()
        {
            if(!player)return;
            transform.position=player.transform.position;
            var emission=rain.emission;emission.rateOverTime=900*intensity;
            if(Time.time>=nextSplash)
            {
                nextSplash=Time.time+.12f;
                var offset=new Vector3(Random.Range(-9,9),8,Random.Range(-9,9));
                if(Physics.Raycast(player.transform.position+offset,Vector3.down,out var hit,25,1,QueryTriggerInteraction.Ignore))
                {splashes.transform.position=hit.point+hit.normal*.05f;splashes.Emit(6);}
            }
            if(Time.time>=nextFlash)
            {nextFlash=Time.time+Random.Range(22,42);flashUntil=Time.time+.22f;thunderAt=Time.time+Random.Range(1.5f,3);}
            if(lightning)lightning.intensity=Time.time<flashUntil?flashIntensity*(reducedFlashes?.15f:1):0;
            if(thunderAt>0&&Time.time>=thunderAt){thunderAt=0;if(thunder)thunder.Play();}
        }
    }
}
