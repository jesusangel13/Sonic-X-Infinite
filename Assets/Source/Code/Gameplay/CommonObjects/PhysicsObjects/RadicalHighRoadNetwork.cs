using System;
using UnityEngine;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    // Samples the existing asphalt meshes. This contains no road geometry and excludes loops.
    public sealed class RadicalHighRoadNetwork : MonoBehaviour
    {
        [Serializable] public class Sector
        {
            public string name;
            public Vector3[] points;
            [NonSerialized] public float[] distances;
            public float Length => distances == null ? 0 : distances[distances.Length-1];
            public void Prepare()
            {
                distances=new float[points.Length];
                for(int i=1;i<points.Length;i++)distances[i]=distances[i-1]+Vector3.Distance(points[i-1],points[i]);
            }
            public Vector3 Sample(float distance,out Vector3 forward)
            {
                if(distances==null)Prepare();
                int i=Array.BinarySearch(distances,Mathf.Clamp(distance,0,Length));if(i<0)i=~i;i=Mathf.Clamp(i,1,points.Length-1);
                forward=(points[i]-points[i-1]).normalized;
                return Vector3.Lerp(points[i-1],points[i],Mathf.InverseLerp(distances[i-1],distances[i],distance));
            }
            public float Nearest(Vector3 point,out float distance)
            {
                if(distances==null)Prepare();float best=float.PositiveInfinity;distance=0;
                for(int i=1;i<points.Length;i++)
                {
                    var delta=points[i]-points[i-1];float t=Mathf.Clamp01(Vector3.Dot(point-points[i-1],delta)/delta.sqrMagnitude);
                    float sqr=(point-(points[i-1]+delta*t)).sqrMagnitude;
                    if(sqr<best){best=sqr;distance=Mathf.Lerp(distances[i-1],distances[i],t);}
                }
                return best;
            }
        }
        [SerializeField] public Sector[] sectors;
        private void Awake(){foreach(var sector in sectors)sector.Prepare();}
        public int Connected(int sector,bool forward)
        {
            var points=sectors[sector].points;var endpoint=forward?points[points.Length-1]:points[0];
            for(int i=0;i<sectors.Length;i++)
            {
                if(i==sector)continue;var other=sectors[i].points;
                if(Vector3.Distance(endpoint,forward?other[0]:other[other.Length-1])<1)return i;
            }
            return -1;
        }
        public int Nearest(Vector3 point,out float distance,out float error)
        {
            int index=-1;distance=0;error=float.PositiveInfinity;
            for(int i=0;i<sectors.Length;i++)
            {
                float sqr=sectors[i].Nearest(point,out float d);
                if(sqr<error){error=sqr;distance=d;index=i;}
            }
            error=Mathf.Sqrt(error);return index;
        }
    }
}
