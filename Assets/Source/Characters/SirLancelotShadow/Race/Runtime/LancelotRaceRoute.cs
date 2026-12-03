using UnityEngine;
namespace SirLancelotShadow.Boss {
 // Samples are derived from the original asphalt ribbon, including its bank and loops.
 public sealed class LancelotRaceRoute:MonoBehaviour {
  public Vector3[] points,ups; public float[] distances; public string[] sectors;
  public float Length=>distances==null||distances.Length==0?0:distances[^1];
  public int Segment(float d){int lo=0,hi=distances.Length-2;while(lo<hi){int mid=(lo+hi+1)/2;if(distances[mid]<=d)lo=mid;else hi=mid-1;}return lo;}
  public Vector3 Sample(float d,out Quaternion rotation){d=Mathf.Clamp(d,0,Length);int i=Segment(d);float t=Mathf.InverseLerp(distances[i],distances[i+1],d);var forward=(points[i+1]-points[i]).normalized;var up=Vector3.Slerp(ups[i],ups[i+1],t);rotation=Quaternion.LookRotation(forward,up);return Vector3.Lerp(points[i],points[i+1],t);}
  public float Nearest(Vector3 p,float previous,float back=90,float ahead=250){float best=float.MaxValue,result=previous;int start=Segment(Mathf.Max(0,previous-back)),end=Segment(Mathf.Min(Length,previous+ahead));for(int i=start;i<=end;i++){var delta=points[i+1]-points[i];float t=Mathf.Clamp01(Vector3.Dot(p-points[i],delta)/delta.sqrMagnitude);float error=(p-points[i]-delta*t).sqrMagnitude;if(error<best){best=error;result=Mathf.Lerp(distances[i],distances[i+1],t);}}return result;}
  public bool Safe(float d){int i=Segment(d);return ups[i].y>.9f&&Vector3.Angle(points[i+1]-points[i],Vector3.ProjectOnPlane(points[i+1]-points[i],Vector3.up))<12&&!sectors[i].Contains("Loop");}
 }
}
