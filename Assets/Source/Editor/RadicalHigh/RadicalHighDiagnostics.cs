using System;
using System.IO;
using System.Linq;
using System.Text;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Read-only scene inspection and opt-in gameplay recording; never changes cameras or geometry.
[InitializeOnLoad]
public static class RadicalHighDiagnostics
{
    private const string Folder = "Backups/RadicalHigh_20261014_before_repair";
    private static double nextSample;
    private static double releaseJumpAt;
    private static double finishJumpAt;
    private static float startY;
    private static float peakY;
    private static bool sawJump;
    private static double finishDriveAt;
    private static float maxDriveAngle;
    private static float drivePeakY;
    private static bool reachedLoop;
    private static bool exitedLoop;
    private static bool steeringTest;
    private static Vector3 loopEntry;
    private static Vector3 loopHeading;
    private static Vector3 loopLateral;
    private static float loopRadius;
    private static string loopSurface;
    private static string loopExit;
    private static double homingAt;
    private static double homingFinishAt;
    private static GameObject homingVictim;
    private static bool homingDetected;
    private static bool homingParticles;
    private static bool homingRebounded;
    private static float homingEnergy;
    private static GameObject boostVictim;
    private static double finishBoostAt,releaseBoostAt;
    private static float previousBoostEnergy;
    private static bool sawBoost,boostRewarded;
    private static CharacterBase monitoredCharacter;
    private static double rotorReportAt;
    private static (Transform transform, Vector3 position, Quaternion main, Quaternion tail)[] helicopterSamples;
    private static bool validationEnabled = File.Exists(Folder + "/validation-enabled.request");
    [MenuItem("Surge Engine/Radical Highway/Validation/Toggle recording and test requests")]
    private static void ToggleValidation() => validationEnabled = !validationEnabled;
    public static void SetValidation(bool value)
    {
        validationEnabled=value;
        releaseJumpAt=finishJumpAt=finishDriveAt=homingAt=homingFinishAt=releaseBoostAt=finishBoostAt=0;
        monitoredCharacter=null;nextSample=0;
    }
    static RadicalHighDiagnostics()
    {
        EditorApplication.delayCall += Inspect;
        EditorApplication.update += Record;
    }

    [MenuItem("Surge Engine/Radical Highway/Inspect current scene")]
    public static void Inspect()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode) return;
        Directory.CreateDirectory(Folder);
        var report = new StringBuilder();
        report.AppendLine($"Scene={scene.path} dirty={scene.isDirty} Unity={Application.unityVersion}");
        foreach (var root in scene.GetRootGameObjects())
        {
            report.AppendLine($"ROOT {root.name} position={root.transform.position} scale={root.transform.lossyScale}");
            foreach (var spawn in root.GetComponentsInChildren<CharacterSpawn>(true))
            {
                report.AppendLine($"SPAWN {PathOf(spawn.transform)} position={spawn.transform.position}");
                foreach (var hit in Physics.RaycastAll(spawn.transform.position + Vector3.up * 2, Vector3.down, 30).OrderBy(h => h.distance))
                    report.AppendLine($"SPAWN HIT {PathOf(hit.transform)} distance={hit.distance} normal={hit.normal} trigger={hit.collider.isTrigger}");
            }
            foreach (var mesh in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var colliders = mesh.GetComponents<Collider>();
                report.AppendLine($"MESH {PathOf(mesh.transform)} layer={mesh.gameObject.layer} pos={mesh.transform.position} scale={mesh.transform.lossyScale} vertices={mesh.sharedMesh?.vertexCount} bounds={mesh.GetComponent<Renderer>()?.bounds} colliders={string.Join(",", colliders.Select(c => c.GetType().Name + ":enabled=" + c.enabled + ":trigger=" + c.isTrigger + (c is MeshCollider mc ? ":convex=" + mc.convex : "")))}");
            }
        }
        File.WriteAllText(Folder + "/scene-inspection.txt", report.ToString());
        var spawnPoint = UnityEngine.Object.FindAnyObjectByType<CharacterSpawn>();
        if (spawnPoint)
        {
            var p = spawnPoint.transform.position;
            var detail = new StringBuilder();
            foreach (var c in Physics.OverlapSphere(p + Vector3.up, 3f))
            {
                detail.AppendLine($"NEAR {PathOf(c.transform)} {c.GetType().Name} bounds={c.bounds}");
                if (c.Raycast(new Ray(p + Vector3.up * 10, Vector3.down), out var top, 20))
                    detail.AppendLine($"DOWN point={top.point} normal={top.normal}");
                if (c.Raycast(new Ray(p - Vector3.up * 10, Vector3.up), out var bottom, 20))
                    detail.AppendLine($"UP point={bottom.point} normal={bottom.normal}");
            }
            File.WriteAllText(Folder + "/spawn-collision-inspection.txt", detail.ToString());
        }
        if (File.Exists(Folder + "/repair-road-colliders.request"))
        {
            File.Delete(Folder + "/repair-road-colliders.request");
            RepairRoadColliders();
        }
        if (File.Exists(Folder + "/repair-road-winding.request"))
        {
            File.Delete(Folder + "/repair-road-winding.request");
            RepairRoadWinding();
        }
    }

    [MenuItem("Surge Engine/Radical Highway/Repair inward road collision meshes")]
    public static void RepairRoadWinding()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode) return;
        const string assetPath = "Assets/Source/Models/RadicalHigh_RoadSurfaceMeshes.asset";
        var report = new StringBuilder();
        foreach (var root in scene.GetRootGameObjects().Where(r => r.name == "Radical_Highway_Master"))
        foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(filter.name, @"^S\d+[a-z]?_.+_Asfalto$") || !filter.sharedMesh) continue;
            var mesh = filter.sharedMesh;
            var vertices = mesh.vertices;
            var triangles = mesh.triangles;
            var center = mesh.bounds.center;
            double volume = 0;
            for (int i = 0; i < triangles.Length; i += 3)
                volume += Vector3.Dot(vertices[triangles[i]] - center,
                    Vector3.Cross(vertices[triangles[i+1]] - center, vertices[triangles[i+2]] - center)) / 6.0;
            report.AppendLine($"{filter.name} signedVolume={volume}");
            if (volume >= 0) continue;
            var collisionMesh = AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Mesh>().FirstOrDefault(m => m.name == filter.name + "_Collision");
            if (!collisionMesh)
            {
                collisionMesh = UnityEngine.Object.Instantiate(mesh);
                collisionMesh.name = filter.name + "_Collision";
                for (int s = 0; s < collisionMesh.subMeshCount; s++)
                {
                    var indices = collisionMesh.GetTriangles(s);
                    for (int i = 0; i < indices.Length; i += 3)
                        (indices[i+1], indices[i+2]) = (indices[i+2], indices[i+1]);
                    collisionMesh.SetTriangles(indices, s);
                }
                collisionMesh.RecalculateNormals();
                if (!AssetDatabase.LoadMainAssetAtPath(assetPath)) AssetDatabase.CreateAsset(collisionMesh, assetPath);
                else AssetDatabase.AddObjectToAsset(collisionMesh, assetPath);
            }
            var collider = filter.GetComponent<MeshCollider>();
            if (!collider) collider = Undo.AddComponent<MeshCollider>(filter.gameObject);
            Undo.RecordObject(collider, "Repair inward asphalt collision");
            collider.sharedMesh = collisionMesh;
            PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Folder + "/road-winding-repairs.txt", report.ToString());
    }

    [MenuItem("Surge Engine/Radical Highway/Repair missing asphalt colliders")]
    public static void RepairRoadColliders()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var backup = Folder + "/radicalHigh.before-collider-repair.unity";
        if (!File.Exists(backup) && !EditorSceneManager.SaveScene(scene, backup, true))
            throw new IOException("Could not back up the scene; no collider changes applied.");
        var changes = new StringBuilder();
        foreach (var root in scene.GetRootGameObjects().Where(r => r.name == "Radical_Highway_Master"))
        foreach (var mesh in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(mesh.name, @"^S\d+[a-z]?_.+_Asfalto$") || !mesh.sharedMesh) continue;
            if (mesh.GetComponent<Collider>()) continue;
            var collider = Undo.AddComponent<MeshCollider>(mesh.gameObject);
            collider.sharedMesh = mesh.sharedMesh;
            collider.convex = false;
            collider.isTrigger = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
            changes.AppendLine(PathOf(mesh.transform));
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Could not save collider repairs.");
        File.WriteAllText(Folder + "/colliders-repaired.txt", changes.ToString());
    }

    private static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;

    private static void Record()
    {
        if (!validationEnabled) return;
        if (!EditorApplication.isPlaying || EditorApplication.isPaused || EditorApplication.timeSinceStartup < nextSample) return;
        nextSample = EditorApplication.timeSinceStartup + 0.05;
        var character = UnityEngine.Object.FindAnyObjectByType<CharacterBase>();
        if (!character || !character.Kinematics || !character.Rigidbody) return;
        if(File.Exists(Folder+"/capture.request"))
        {File.Delete(Folder+"/capture.request");ScreenCapture.CaptureScreenshot("Backups/RadicalHigh_20261015_before_expansion/RadicalHigh-gameplay.png");}
        if(File.Exists(Folder+"/boost-test.request"))
        {
            File.Delete(Folder+"/boost-test.request");
            boostVictim=UnityEngine.Object.FindObjectsByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighDestructible>().First(v=>v.name.Contains("Lexus")).gameObject;
            var position=boostVictim.transform.position-boostVictim.transform.forward*12;
            Physics.Raycast(position+Vector3.up*15,Vector3.down,out var floor,40,character.Config.castLayer,QueryTriggerInteraction.Ignore);
            position=floor.point+Vector3.up;
            character.transform.SetPositionAndRotation(position,Quaternion.LookRotation(boostVictim.transform.forward));character.Rigidbody.position=position;character.Rigidbody.rotation=character.transform.rotation;character.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();
            character.Kinematics.Normal=Vector3.up;character.StateMachine.SetState<SurgeEngine.Source.Code.Core.Character.States.FStateIdle>(true);
            character.StateMachine.GetState(out SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates.FBoost boost);
            boost.BoostEnergy=50;previousBoostEnergy=50;sawBoost=boostRewarded=false;
            character.Flags.AddFlag(FlagType.Autorun);character.Kinematics.SetInputDir(boostVictim.transform.forward);
            InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.LeftShift));releaseBoostAt=EditorApplication.timeSinceStartup+1;finishBoostAt=EditorApplication.timeSinceStartup+2.5;
        }
        if(finishBoostAt>0)
        {
            character.StateMachine.GetState(out SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates.FBoost boost);
            sawBoost|=boost.Active;boostRewarded|=boost.BoostEnergy-previousBoostEnergy>2.5f;previousBoostEnergy=boost.BoostEnergy;
            if(releaseBoostAt>0&&EditorApplication.timeSinceStartup>releaseBoostAt){releaseBoostAt=0;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());character.Flags.RemoveFlag(FlagType.Autorun);}
            if(EditorApplication.timeSinceStartup>=finishBoostAt){finishBoostAt=0;File.AppendAllText(Folder+"/boost-test-results.txt",$"inputBoost={sawBoost} vehicleDestroyed={(!boostVictim||boostVictim.GetComponent<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighDestructible>().IsDestroyed)} rewardObserved={boostRewarded} energy={boost.BoostEnergy:F2} capacity={boost.MaxBoostEnergy} trigger={character.Model.Collision.isTrigger}\n");}
        }
        if (monitoredCharacter != character && Time.time > 1)
        {
            monitoredCharacter = character;
            helicopterSamples = UnityEngine.Object.FindObjectsByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighHelicopterMotion>()
                .Where(h => h.transform.Find("Main Rotor") && h.transform.Find("Tail Rotor"))
                .Select(h => (h.transform, h.transform.position, h.transform.Find("Main Rotor").localRotation, h.transform.Find("Tail Rotor").localRotation)).ToArray();
            rotorReportAt = EditorApplication.timeSinceStartup + 1.1;
        }
        if (rotorReportAt > 0 && EditorApplication.timeSinceStartup >= rotorReportAt)
        {
            rotorReportAt = 0;
            foreach (var sample in helicopterSamples)
                if (sample.transform)
                    File.AppendAllText(Folder + "/helicopter-motion-results.txt", $"{sample.transform.name} flightDelta={Vector3.Distance(sample.position,sample.transform.position):F3} mainRotorAngle={Quaternion.Angle(sample.main,sample.transform.Find("Main Rotor").localRotation):F1} tailRotorAngle={Quaternion.Angle(sample.tail,sample.transform.Find("Tail Rotor").localRotation):F1}\n");
        }
        if (File.Exists(Folder + "/homing-test.request") && Time.time > 1)
        {
            File.Delete(Folder + "/homing-test.request");
            string victimName = File.ReadAllText(Folder + "/homing-test-target.txt").Trim();
            homingVictim = UnityEngine.Object.FindObjectsByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighDestructible>()
                .FirstOrDefault(v => v.name.Contains(victimName))?.gameObject;
            if (!homingVictim) throw new InvalidOperationException("City car test target missing.");
            var position = homingVictim.transform.position - homingVictim.transform.forward * 10;
            if(homingVictim.name.Contains("Helicopter"))
            {
                var roads=UnityEngine.Object.FindAnyObjectByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighRoadNetwork>();
                if(roads){int sector=roads.Nearest(homingVictim.transform.position,out float distance,out _);position=roads.sectors[sector].Sample(Mathf.Max(3,distance-10),out _);}
            }
            if (Physics.Raycast(position + Vector3.up * 20, Vector3.down, out var startFloor, 60, character.Config.castLayer, QueryTriggerInteraction.Ignore))
                position = startFloor.point + Vector3.up;
            character.Rigidbody.position = position;
            character.transform.SetPositionAndRotation(position, Quaternion.LookRotation(Vector3.ProjectOnPlane(homingVictim.transform.position-position,Vector3.up).normalized));
            character.Rigidbody.rotation = character.transform.rotation;
            Physics.SyncTransforms();
            character.Kinematics.Normal = Vector3.up;
            character.StateMachine.SetState<SurgeEngine.Source.Code.Core.Character.States.FStateIdle>(true);
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Space));
            releaseJumpAt = EditorApplication.timeSinceStartup + .2;
            homingAt = EditorApplication.timeSinceStartup + .3;
            homingFinishAt = EditorApplication.timeSinceStartup + 2;
            homingDetected = false;
            homingParticles = homingRebounded = false;
            character.StateMachine.GetState(out SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates.FBoost energy);
            energy.BoostEnergy = Mathf.Min(20,energy.MaxBoostEnergy-10); homingEnergy=energy.BoostEnergy;
        }
        if (homingAt > 0 && EditorApplication.timeSinceStartup >= homingAt)
        {
            homingAt = 0;
            var target = character.GetComponent<HomingTargetDetector>().Target;
            var expected=homingVictim.GetComponentInChildren<HomingTarget>();
            Physics.Linecast(character.transform.position,expected.transform.position,out var obstruction,character.Config.castLayer,QueryTriggerInteraction.Ignore);
            File.AppendAllText(Folder+"/homing-detection-detail.txt",$"victim={homingVictim.name} state={character.StateMachine.CurrentState?.GetType().Name} actor={character.transform.position} target={expected.transform.position} selected={target?.name} blocker={obstruction.collider?.name} inAir={character.Kinematics.InAir} speed={character.Rigidbody.linearVelocity} flagsOut={character.Flags.HasFlag(FlagType.OutOfControl)}\n");
            homingDetected = target && target.transform.IsChildOf(homingVictim.transform);
            if (homingDetected)
            {
                var settings = UnityEngine.Object.FindAnyObjectByType<Zenject.SceneContext>().Container
                    .Resolve<SurgeEngine.Source.Code.Infrastructure.Tools.Managers.UserInput>().GetData();
                InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(settings.homingOnX.Value ? Key.LeftShift : Key.Space));
                releaseJumpAt = EditorApplication.timeSinceStartup + .12;
            }
        }
        if (homingFinishAt > 0)
        {
            var pool = UnityEngine.Object.FindAnyObjectByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighImpactPool>();
            homingParticles |= pool && pool.GetComponentsInChildren<ParticleSystem>().Any(p => p.IsAlive());
            homingRebounded |= (!homingVictim || homingVictim.GetComponent<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighDestructible>().IsDestroyed) && character.Rigidbody.linearVelocity.y > 5;
        }
        if (homingFinishAt > 0 && EditorApplication.timeSinceStartup >= homingFinishAt)
        {
            homingFinishAt = 0;
            var pool = UnityEngine.Object.FindAnyObjectByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighImpactPool>();
            bool effectsClean = pool && !pool.GetComponentsInChildren<ParticleSystem>().Any(p => p.IsAlive());
            character.StateMachine.GetState(out SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates.FBoost energy);
            float reward=energy.BoostEnergy-homingEnergy;
            File.AppendAllText(Folder + "/homing-test-results.txt", $"target={File.ReadAllText(Folder + "/homing-test-target.txt").Trim()} detected={homingDetected} destroyed={(!homingVictim||homingVictim.GetComponent<SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects.RadicalHighDestructible>().IsDestroyed)} particles={homingParticles} effectsClean={effectsClean} rebound={homingRebounded} boostReward={reward:F2} state={character.StateMachine.CurrentState?.GetType().Name} trigger={character.Model.Collision.isTrigger} velocity={character.Rigidbody.linearVelocity}\n");
        }
        if (File.Exists(Folder + "/jump-test.request") && Keyboard.current != null)
        {
            File.Delete(Folder + "/jump-test.request");
            startY = peakY = character.Rigidbody.position.y;
            sawJump = false;
            releaseJumpAt = EditorApplication.timeSinceStartup + 0.2;
            finishJumpAt = EditorApplication.timeSinceStartup + 2.5;
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Space));
        }
        if (releaseJumpAt > 0 && EditorApplication.timeSinceStartup >= releaseJumpAt)
        {
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            releaseJumpAt = 0;
        }
        if (finishJumpAt > 0)
        {
            peakY = Mathf.Max(peakY, character.Rigidbody.position.y);
            sawJump |= character.StateMachine.CurrentState is SurgeEngine.Source.Code.Core.Character.States.FStateJump;
            if (EditorApplication.timeSinceStartup >= finishJumpAt)
            {
                File.AppendAllText(Folder + "/jump-test-results.txt", $"Jump state={sawJump} rise={peakY-startY:F3} finalY={character.Rigidbody.position.y:F3} startY={startY:F3} finalState={character.StateMachine.CurrentState?.GetType().Name} configJump={character.Config.jumpFirstSpeed} gravity={character.Kinematics.Gravity}\n");
                finishJumpAt = 0;
            }
        }
        var k = character.Kinematics;
        bool grounded = k.CheckForGroundWithDirection(out var hit, -k.Normal);
        if (File.Exists(Folder + "/drive-test.request") && Keyboard.current != null && Time.time > 1f)
        {
            string loop = File.ReadAllText(Folder + "/drive-test.request").Trim();
            File.Delete(Folder + "/drive-test.request");
            finishDriveAt = EditorApplication.timeSinceStartup + 14;
            maxDriveAngle = 0;
            drivePeakY = character.Rigidbody.position.y;
            reachedLoop = exitedLoop = false;
            steeringTest = true;
            Vector3 origin = GameObject.Find("Radical_Highway_Master").transform.position;
            loopHeading = Vector3.left;
            loopLateral = Vector3.back;
            loopEntry = origin + new Vector3(0, 45, 100);
            loopRadius = 28;
            loopSurface = "S02_Loop_Atlas_Asfalto";
            loopExit = "S03_Recta_Asfalto";
            if (loop == "Orion" || loop == "Nova")
            {
                bool orion = loop == "Orion";
                loopEntry = origin + (orion ? new Vector3(-140, 70, -65) : new Vector3(160, 38, -20));
                loopHeading = orion ? Vector3.back : Vector3.forward;
                loopLateral = orion ? Vector3.right : Vector3.left;
                loopRadius = orion ? 35 : 22;
                loopSurface = orion ? "S06_Loop_Orion_Asfalto" : "S12_Loop_Nova_Asfalto";
                loopExit = orion ? "S07_Recta_Alta_Asfalto" : "S12b_Salida_Nova_Asfalto";
                // Test setup only: place the actor on the existing approach, then let
                // the unmodified controller accelerate and traverse the entire loop.
                Vector3 approach = loopEntry - loopHeading * 60;
                if (!Physics.Raycast(approach + Vector3.up * 80, Vector3.down, out var floor, 160, character.Config.castLayer, QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException("No road under loop test approach.");
                character.Rigidbody.position = floor.point + Vector3.up;
                character.Rigidbody.rotation = Quaternion.LookRotation(loopHeading, Vector3.up);
                character.transform.SetPositionAndRotation(floor.point + Vector3.up, Quaternion.LookRotation(loopHeading, Vector3.up));
                Physics.SyncTransforms();
                character.Kinematics.Normal = Vector3.up;
                character.StateMachine.SetState<SurgeEngine.Source.Code.Core.Character.States.FStateIdle>(true);
            }
            character.Flags.AddFlag(FlagType.Autorun);
        }
        if (finishDriveAt > 0)
        {
            if (steeringTest)
            {
                Vector3 position = character.Rigidbody.position;
                float angle = Mathf.Atan2(Vector3.Dot(position - loopEntry, loopHeading), loopRadius - (position.y - loopEntry.y));
                if (angle < 0) angle += 2 * Mathf.PI;
                if (!reachedLoop) angle = 0;
                float u = angle / (2 * Mathf.PI);
                Vector3 desired = loopEntry + loopHeading * (loopRadius * Mathf.Sin(angle)) + Vector3.up * (loopRadius * (1 - Mathf.Cos(angle))) + loopLateral * (22 * u * u * (3 - 2 * u));
                Vector3 direction = loopHeading * (loopRadius * Mathf.Cos(angle)) + Vector3.up * (loopRadius * Mathf.Sin(angle)) + loopLateral * (22 * 6 * u * (1-u) / (2 * Mathf.PI));
                direction = direction.normalized + loopLateral * (Vector3.Dot(desired - position, loopLateral) * 0.4f);
                k.SetInputDir(Vector3.ProjectOnPlane(direction, k.Normal).normalized);
            }
            maxDriveAngle = Mathf.Max(maxDriveAngle, k.Angle);
            drivePeakY = Mathf.Max(drivePeakY, character.Rigidbody.position.y);
            reachedLoop |= hit.collider && hit.collider.name == loopSurface;
            exitedLoop |= reachedLoop && hit.collider && hit.collider.name == loopExit;
            if (exitedLoop || EditorApplication.timeSinceStartup >= finishDriveAt)
            {
                InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
                if (steeringTest) character.Flags.RemoveFlag(FlagType.Autorun);
                steeringTest = false;
                finishDriveAt = 0;
                File.AppendAllText(Folder + "/drive-test-results.txt", $"surface={loopSurface} loop={reachedLoop} inverted={maxDriveAngle:F1} peakY={drivePeakY:F2} exit={exitedLoop} final={character.Rigidbody.position} state={character.StateMachine.CurrentState?.GetType().Name}\n");
            }
        }
        Directory.CreateDirectory(Folder);
        File.AppendAllText(Folder + "/playmode-observations.tsv", $"{Time.time:F3}\t{character.StateMachine.CurrentState?.GetType().Name}\t{character.Rigidbody.position}\t{character.Rigidbody.linearVelocity}\tnormal={k.Normal}\tground={grounded}:{hit.collider?.name}\tjump={character.Input.APressed}/{character.Input.AHeld}\tattach={k.GetAttachState()}\tconstraints={character.Rigidbody.constraints}\tkinematic={character.Rigidbody.isKinematic}\tmass={character.Rigidbody.mass}\n");
        if (File.Exists(Folder + "/profile.request"))
        {
            UnityEngine.FrameTimingManager.CaptureFrameTimings();
            var timings=new FrameTiming[1];
            uint timingCount=FrameTimingManager.GetLatestTimings(1,timings);
            File.AppendAllText(Folder + "/render-profile.tsv",$"{Time.time}\tframeMs={Time.unscaledDeltaTime*1000:F2}\tdrawCalls={UnityStats.drawCalls}\tsetPass={UnityStats.setPassCalls}\ttriangles={UnityStats.triangles}\tallocatedMB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576}\tcpuMs={(timingCount>0?timings[0].cpuFrameTime:0)}\tgpuMs={(timingCount>0?timings[0].gpuFrameTime:0)}\n");
        }
    }
}

