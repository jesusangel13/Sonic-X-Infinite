using UnityEngine;
namespace SirLancelotShadow.Boss {
 // The delivered package contains no C# source. This adapter implements the requested API.
 // It changes renderers only; the authored Animator, rig and collision stay active.
 [DisallowMultipleComponent] public sealed class SpinDashController:MonoBehaviour {
  public Renderer[] characterParts; public GameObject sphereMesh;
  public bool IsSphere{get;private set;}
  public void SwitchToSphere(){IsSphere=true;foreach(var r in characterParts)if(r)r.enabled=false;if(sphereMesh)sphereMesh.SetActive(true);}
  public void SwitchToCharacter(){IsSphere=false;foreach(var r in characterParts)if(r)r.enabled=true;if(sphereMesh)sphereMesh.SetActive(false);}
  public void ResetMeshes()=>SwitchToCharacter();
  void OnDisable(){ResetMeshes();}
 }
}
