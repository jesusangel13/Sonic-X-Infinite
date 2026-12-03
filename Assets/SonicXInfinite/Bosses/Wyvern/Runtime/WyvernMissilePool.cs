using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernMissilePool : MonoBehaviour
    {
        public WyvernBattleManager battle;public GameObject missilePrefab;public int capacity=48;
        WyvernMissile[] missiles;public int Launched {get;private set;}public int Reflected {get;private set;}public int ReturnedHits {get;private set;}
        public int ActiveCount {get{int n=0;if(missiles!=null)foreach(var m in missiles)if(m.gameObject.activeSelf)n++;return n;}}
        void Awake(){missiles=new WyvernMissile[capacity];for(int i=0;i<capacity;i++){var go=Instantiate(missilePrefab,transform);go.name="Misil reutilizable "+i;var m=go.GetComponent<WyvernMissile>();m.pool=this;missiles[i]=m;go.SetActive(false);}}
        public WyvernMissile Launch(Vector3 position,Vector3 forward){foreach(var m in missiles)if(!m.gameObject.activeSelf){m.Activate(position,forward);Launched++;return m;}return null;}
        public void ReflectedOne(){Reflected++;}public void ReturnedOne(){ReturnedHits++;}
        public void Clear(){if(missiles!=null)foreach(var m in missiles)m.gameObject.SetActive(false);}
    }
}
