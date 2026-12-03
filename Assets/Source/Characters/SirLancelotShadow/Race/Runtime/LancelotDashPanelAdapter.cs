using UnityEngine;
namespace SirLancelotShadow.Boss {
 // Companion on an existing panel. Sonic continues using the unmodified Surge DashPanel.
 public sealed class LancelotDashPanelAdapter:MonoBehaviour {
  public float speed=48;float ready;
  void OnTriggerEnter(Collider other){var race=other.GetComponentInParent<LancelotRaceController>();if(race&&Time.time>=ready){ready=Time.time+.5f;race.ReceiveDashPanel(speed);}}
 }
}
