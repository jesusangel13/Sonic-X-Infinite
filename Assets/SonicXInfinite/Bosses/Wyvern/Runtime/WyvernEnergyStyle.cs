using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernEnergyStyle:MonoBehaviour
    {
        public GameObject orb,wave,cross;
        public void Select(SuperSkill skill){orb.SetActive(skill!=SuperSkill.SonicBoom&&skill!=SuperSkill.CrossSlash);wave.SetActive(skill==SuperSkill.SonicBoom);cross.SetActive(skill==SuperSkill.CrossSlash);}
    }
}
