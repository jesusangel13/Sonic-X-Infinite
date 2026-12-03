using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernSurgeHUD : MonoBehaviour
    {
        public WyvernBattleManager battle;public TMP_Text timeText,scoreText,ringText;public Image boostFill,boostFill2;float elapsed;int restart=-1;Material fillMaterial;
        void Awake(){if(boostFill&&boostFill.material){fillMaterial=new Material(boostFill.material);boostFill.material=fillMaterial;}}
        void Update(){if(!battle)return;if(restart!=battle.Restarts){restart=battle.Restarts;elapsed=0;}if(battle.IsSimulating)elapsed+=Time.deltaTime;
            if(timeText)timeText.text=$"<mspace=0.7em>{(int)elapsed/60:00}:{(int)elapsed%60:00}:{(int)(elapsed*100)%100:00}";
            if(scoreText)scoreText.text=$"<mspace=1.0em>{Mathf.RoundToInt((battle.config.bossHealth-battle.boss.Health)*10):000000}";
            if(ringText)ringText.text=$"{Mathf.CeilToInt(battle.Rings):000}";
            float fill=battle.player.BoostEnergy/100f;if(fillMaterial&&fillMaterial.HasProperty("_BoostAmount"))fillMaterial.SetFloat("_BoostAmount",fill);if(boostFill2)boostFill2.fillAmount=fill;
        }
        void OnDestroy(){if(fillMaterial)Destroy(fillMaterial);}
    }
}
