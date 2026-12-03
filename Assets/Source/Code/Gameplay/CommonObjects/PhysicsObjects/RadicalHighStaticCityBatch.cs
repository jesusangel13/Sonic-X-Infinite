using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    // Buildings stay individually cullable; static shared geometry is prepared once per scene.
    [DisallowMultipleComponent]
    public sealed class RadicalHighStaticCityBatch : MonoBehaviour
    {
        private void Start()
        {
            StaticBatchingUtility.Combine(gameObject);
        }
    }
}
