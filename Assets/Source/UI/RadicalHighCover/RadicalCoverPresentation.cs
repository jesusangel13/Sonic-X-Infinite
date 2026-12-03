using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurgeEngine.RadicalCover
{
    // The original shared preview remains the selection source of truth.
    public sealed class RadicalCoverPresentation : MonoBehaviour
    {
        public Image originalImage;
        public TMP_Text originalTitle;
        public Sprite cover;
        public GameObject presentation;
        bool owned, imageEnabled, titleEnabled;
        void LateUpdate()
        {
            bool selected = originalImage && originalImage.sprite == cover && cover;
            if (selected && !owned)
            {
                imageEnabled = originalImage.enabled;
                titleEnabled = originalTitle.enabled;
                owned = true;
                originalImage.enabled = false;
                originalTitle.enabled = false;
                presentation.SetActive(true);
            }
            else if (!selected) Restore();
        }
        void OnDisable() { Restore(); }
        void Restore()
        {
            if (!owned) return;
            if (originalImage) originalImage.enabled = imageEnabled;
            if (originalTitle) originalTitle.enabled = titleEnabled;
            if (presentation) presentation.SetActive(false);
            owned = false;
        }
    }
}
