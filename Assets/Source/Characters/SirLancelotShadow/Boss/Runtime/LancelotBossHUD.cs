using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
namespace SirLancelotShadow.Boss {
 public sealed class LancelotBossHUD : MonoBehaviour {
  public CanvasGroup healthGroup,defeatGroup,introductionGroup;
  public Image healthFill;
  public TMP_Text healthText,phaseText,warningText;
  public RectTransform defeatCard;
  public Button retry,menu,exit;
  LancelotBossEncounter boss;float shownHealth=1,defeatTime;bool defeat;
  public void Bind(LancelotBossEncounter encounter){
   boss=encounter;retry.onClick.AddListener(()=>boss.Retry());menu.onClick.AddListener(()=>boss.Leave(true));exit.onClick.AddListener(()=>boss.Leave(false));HideDefeat();
  }
  void Update(){
   if(!boss)return;
   bool show=!boss.race&&boss.State!=LancelotBossState.Dormant&&boss.State!=LancelotBossState.Complete&&!defeat;
   if(introductionGroup){bool intro=boss.race&&boss.State==LancelotBossState.Introduction;introductionGroup.alpha=Mathf.MoveTowards(introductionGroup.alpha,intro?1:0,Time.unscaledDeltaTime*5);}
   healthGroup.alpha=Mathf.MoveTowards(healthGroup.alpha,show?1:0,Time.unscaledDeltaTime*3);
   shownHealth=Mathf.MoveTowards(shownHealth,boss.Health/(float)boss.maxHealth,Time.unscaledDeltaTime*1.5f);
   healthFill.fillAmount=shownHealth;healthText.text=$"{boss.Health:00} / {boss.maxHealth:00}";
   phaseText.text=boss.PhaseTwo?"FASE II · ALAS DOOM":"CABALLERO DE LA SOMBRA";
   warningText.text=boss.State switch {
    LancelotBossState.Introduction=>"SIR LANCELOT SHADOW",
    LancelotBossState.Spears=>"DOOM SPEARS · ¡ESQUIVA LA LÍNEA DORADA!",
    LancelotBossState.Sword=>"ESPADA · ¡ALÉJATE!",
    LancelotBossState.Boost=>"BOOST · ¡MUÉVETE A UN LADO!",
    LancelotBossState.Wings=>"LAS ALAS DOOM DESPIERTAN",
    LancelotBossState.AirAttack=>"ATAQUE AÉREO · ¡SIGUE MOVIÉNDOTE!",
    LancelotBossState.Recovery=>"¡AHORA! SALTA Y USA HOMING ATTACK",
    LancelotBossState.Hurt=>"IMPACTO CONFIRMADO",
    LancelotBossState.Vulnerable=>"¡ESTÁ AGOTADO! · SALTA Y USA HOMING ATTACK",
    LancelotBossState.Defeated=>"¡SIR LANCELOT HA SIDO DERROTADO!",
    _=>""
   };
   if(boss.race&&(boss.State==LancelotBossState.Introduction||boss.race.Action==LancelotRaceAction.QTE||boss.race.Action==LancelotRaceAction.FinalStrike))warningText.text="";
   if(boss.race&&boss.Fighting){phaseText.text=boss.FinalPhase?"GOLPE FINAL · HOMING ATTACK":"DUELO · SIR LANCELOT SHADOW";warningText.text=boss.race.Action==LancelotRaceAction.QTE||boss.race.Action==LancelotRaceAction.FinalStrike?"":boss.race.Warning;}
   else if(boss.Fighting&&boss.Player&&!boss.Contains(boss.Player.transform.position,-4))warningText.text="REGRESA AL ÁREA DE COMBATE";
   if(defeat){defeatTime+=Time.unscaledDeltaTime;defeatGroup.alpha=Mathf.SmoothStep(0,1,Mathf.Clamp01(defeatTime/.65f));defeatCard.anchoredPosition=new Vector2(Mathf.Lerp(-70,0,Mathf.SmoothStep(0,1,Mathf.Clamp01(defeatTime/.8f))),0);}
  }
  public void ShowDefeat(){defeat=true;defeatTime=0;defeatGroup.gameObject.SetActive(true);defeatGroup.interactable=true;defeatGroup.blocksRaycasts=true;if(EventSystem.current)EventSystem.current.SetSelectedGameObject(retry.gameObject);}
  public void HideDefeat(){defeat=false;defeatGroup.alpha=0;defeatGroup.interactable=false;defeatGroup.blocksRaycasts=false;defeatGroup.gameObject.SetActive(false);}
 }
}
