using System;
using UnityEngine;
namespace SirLancelotShadow {
 [CreateAssetMenu(menuName="Sir Lancelot/Biblioteca de animaciones")]
 public sealed class LancelotAnimationLibrary : ScriptableObject {
  [Serializable] public sealed class Entry {
   public string label,category,statePath,sourceFile,sourceTake;
   public AnimationClip clip;
   public bool wings,sword,loop;
  }
  public Entry[] entries=Array.Empty<Entry>();
 }
}
