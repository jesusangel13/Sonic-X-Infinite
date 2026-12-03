using UnityEngine;
namespace SirLancelotShadow.Boss {
 public sealed class LancelotRaceEnergy:MonoBehaviour {
  public LancelotRaceController race;public Transform[] anchors;public LineRenderer[] red,black;
  float refresh;readonly Vector3[] points=new Vector3[7];
  void LateUpdate(){bool active=race&&race.boss.Fighting&&(race.Action==LancelotRaceAction.Boost||race.Action==LancelotRaceAction.QTE||race.Action==LancelotRaceAction.SpinDash||race.Action==LancelotRaceAction.ChaosControl);refresh-=Time.deltaTime;
   for(int a=0;a<anchors.Length;a++){red[a].enabled=black[a].enabled=active;if(!active||refresh>0)continue;var center=anchors[a].position;for(int i=0;i<points.Length;i++){float angle=Time.time*27+i*2.6f+a;points[i]=center+transform.right*(Mathf.Sin(angle)*.12f)+transform.up*(i*.065f)+transform.forward*(Mathf.Cos(angle*.7f)*.12f);}red[a].SetPositions(points);black[a].SetPositions(points);}
   if(refresh<=0)refresh=.04f;
  }
 }
}
