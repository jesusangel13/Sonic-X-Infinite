using UnityEngine;
using UnityEngine.SceneManagement;
namespace SonicXInfinite.Menu {
// The old entry scene remains an addressable target for the existing level loaders.
// Stop its UI before Awake creates tweens, then initialize the cinematic scene normally.
[DefaultExecutionOrder(-20000)]
public sealed class MenuEntryRedirect : MonoBehaviour {
 bool redirect;
 void Awake(){
  redirect=SceneManager.GetActiveScene().name=="MainMenu";
  if(!redirect)return;
  foreach(var root in gameObject.scene.GetRootGameObjects())if(root!=gameObject)root.SetActive(false);
 }
 void Start(){if(redirect)SceneManager.LoadScene("SonicXInfinite_MainMenu");}
}
}
