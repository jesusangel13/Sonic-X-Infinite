using UnityEditor;
public sealed class ShadowImportPolicy : AssetPostprocessor {
 void OnPreprocessModel(){
  if(!assetPath.StartsWith("Assets/Source/Characters/SirLancelotShadow/"))return;
  var m=(ModelImporter)assetImporter;
  m.animationType=ModelImporterAnimationType.Generic;
  m.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
  m.importCameras=false;m.importLights=false;m.importVisibility=false;
  m.optimizeGameObjects=false;m.animationCompression=ModelImporterAnimationCompression.Off;
  m.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
 }
}
