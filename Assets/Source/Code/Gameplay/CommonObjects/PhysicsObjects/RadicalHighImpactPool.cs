using UnityEngine;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    public sealed class RadicalHighImpactPool : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] effects;
        public void SetEffects(ParticleSystem[] particles) => effects = particles;
        public void Play(Vector3 position,float scale=1)
        {
            if (effects == null) return;
            foreach (var effect in effects)
            {
                if (!effect || (effect.gameObject.activeSelf && effect.IsAlive(true))) continue;
                effect.transform.position = position;
                effect.transform.localScale=Vector3.one*scale;
                effect.gameObject.SetActive(true);
                effect.Play(true);
                effect.GetComponent<AudioSource>()?.Play();
                return;
            }
            // At most four bursts at once; gameplay damage never waits on a visual effect.
        }
    }
}
