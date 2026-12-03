using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
namespace SonicXInfinite.Integracion
{
    [RequireComponent(typeof(DashRing))]
    public sealed class RadicalHomingDashRing : MonoBehaviour
    {
        public HomingTarget target;
        DashRing ring;float next;
        public int Activations {get;private set;}
        void Awake(){ring=GetComponent<DashRing>();target.OnTargetReached.AddListener(Reached);}
        void Reached(CharacterBase player)
        {
            if(Time.time<next)return;next=Time.time+.2f;
            ring.OnEnter(player.Model.Collision,player);Activations++;
        }
        public void Consumed(CharacterBase player)
        {
            target.gameObject.SetActive(false);
            StopAllCoroutines();StartCoroutine(Restore(player));
        }
        System.Collections.IEnumerator Restore(CharacterBase player)
        {
            yield return new WaitForSeconds(1);
            while(player && !player.Life.IsDead && Vector3.Distance(player.transform.position,transform.position)<7)yield return null;
            if(target)target.gameObject.SetActive(true);
        }
        void OnDestroy(){if(target)target.OnTargetReached.RemoveListener(Reached);}
    }
}
