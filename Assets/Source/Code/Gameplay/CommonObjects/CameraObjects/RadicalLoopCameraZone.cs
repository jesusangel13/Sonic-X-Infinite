using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RadicalLoopCameraZone:MonoBehaviour
    {
        public RadicalLoopCamera cameraPan;
        void OnTriggerStay(Collider other)
        {
            if(cameraPan&&other.TryGetComponent<CharacterBase>(out var p))cameraPan.Consider(p);
        }
        void OnTriggerExit(Collider other)
        {
            if(cameraPan&&other.TryGetComponent<CharacterBase>(out var p)&&cameraPan.Player==p)cameraPan.Release();
        }
        void OnDisable(){if(cameraPan)cameraPan.Release();}
    }
}
