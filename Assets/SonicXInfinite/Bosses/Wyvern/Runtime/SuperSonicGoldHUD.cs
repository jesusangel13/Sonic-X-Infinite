using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SonicXInfinite.Wyvern
{
    public sealed class SuperSonicGoldHUD:MonoBehaviour
    {
        public WyvernBattleManager battle;public TMP_Text rings;public Image fill,decoration;public Animator decorativeAnimator;public CanvasGroup visibility;
        public bool showInTest=true;public float animationFPS=24;
        void LateUpdate(){if(!battle)return;bool visible=showInTest&&battle.visuals&&battle.visuals.forms[(int)battle.visuals.Form].activeInHierarchy;if(visibility)visibility.alpha=visible?1:0;if(rings)rings.text=Mathf.CeilToInt(battle.Rings).ToString("000");if(fill)fill.fillAmount=battle.config.InfiniteBoost?1:battle.player.BoostEnergy/100;if(decorativeAnimator)decorativeAnimator.speed=battle.Paused?0:animationFPS/24;}
    }
}
