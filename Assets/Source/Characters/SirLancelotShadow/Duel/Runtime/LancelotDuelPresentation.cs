using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using SurgeEngine.Source.Code.Core.Character.States;

namespace SirLancelotShadow.Boss
{
    // Encounter-only presentation. The road and the normal camera controllers never move.
    [DisallowMultipleComponent]
    public sealed class LancelotDuelPresentation : MonoBehaviour
    {
        public LancelotBossEncounter boss;
        public ParticleSystem departure, arrival, finalImpact;
        public AudioClip teleportSound;
        [Min(.2f)] public float materializeSeconds = 1.1f;
        [Min(1f)] public float introductionSeconds = 3.6f;
        [Min(.2f)] public float cameraBlendSeconds = .7f;
        [Min(.1f)] public float walkMetersPerCycle = 1.3f;
        [Min(.1f)] public float walkClipSeconds = 2;
        [Min(.5f)] public float victoryWalkSeconds = 3.2f;
        public float soleBelowFootBone=.1f;
        Transform leftFoot,rightFoot;Vector3 visualLocal;bool fitted;
        public float WalkDistance { get; private set; }
        public float Opacity { get; private set; } = 1;
        public bool SonicHasLanded => boss.Player && Physics.Raycast(boss.Player.transform.position, Vector3.down, 1.35f, 1, QueryTriggerInteraction.Ignore) && Mathf.Abs(boss.Player.Rigidbody.linearVelocity.y)<2;
        public bool CameraBlocked { get; private set; }
        Renderer[] renderers;
        Material[][] originals, fades;
        readonly Dictionary<Material, Material> copies = new();
        static readonly string[] colorProperties={"_BaseColor","_UnlitColor","_Color"};
        bool initialized, walking, stopped, playerHeld, defeatPose;
        float victoryProgress, victoryLane, age, sonicAnimatorSpeed = 1;
        Vector3 cameraStart, walkStart;
        Quaternion cameraRotation;
        float cameraFov;
        Camera normalCamera;

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            renderers = boss.appearance.GetComponentsInChildren<Renderer>(true);
            visualLocal=boss.appearance.animator.transform.localPosition;
            foreach(var bone in boss.appearance.animator.GetComponentsInChildren<Transform>(true)){
                if(bone.name=="mixamorig:LeftFoot")leftFoot=bone;if(bone.name=="mixamorig:RightFoot")rightFoot=bone;
            }
            originals = new Material[renderers.Length][]; fades = new Material[renderers.Length][];
            for (int i = 0; i < renderers.Length; i++)
            {
                originals[i] = renderers[i].sharedMaterials;
                fades[i] = new Material[originals[i].Length];
                for (int j = 0; j < originals[i].Length; j++)
                {
                    var source = originals[i][j]; if (!source) continue;
                    if (!copies.TryGetValue(source, out var copy))
                    {
                        copy = new Material(source) { name = source.name + " · transición local", hideFlags = HideFlags.DontSave };
                        if (copy.HasProperty("_SurfaceType")) copy.SetFloat("_SurfaceType", 1);
                        if (copy.HasProperty("_BlendMode")) copy.SetFloat("_BlendMode", 0);
                        HDMaterial.ValidateMaterial(copy);
                        copies.Add(source, copy);
                    }
                    fades[i][j] = copy;
                }
            }
            SetOpacity(0);
        }
        public void SetOpacity(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(value, Opacity) && initialized) return;
            Opacity = value;
            if (!initialized) return;
            foreach (var pair in copies)
                foreach (string property in colorProperties)
                    if (pair.Key.HasProperty(property))
                    { var color = pair.Key.GetColor(property); color.a *= Opacity; pair.Value.SetColor(property, color); }
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i])
                {
                    renderers[i].forceRenderingOff = Opacity <= .001f;
                    renderers[i].sharedMaterials = Opacity >= .999f ? originals[i] : fades[i];
                }
        }
        public void Pulse(bool appearing, Vector3 position)
        {
            var effect = appearing ? arrival : departure;
            if (effect) { effect.transform.position = position + boss.transform.up * .9f; effect.Play(true); }
            if (!appearing) boss.PlayCue(teleportSound);
        }
        public void BeginIntroduction()
        {
            Initialize(); ResetPlayerAnimation();
            age = 0; walking = stopped = defeatPose = playerHeld = false;
            boss.race.PositionIntroduction();boss.race.AlignPresentation();
            Pulse(true, boss.transform.position); boss.PlayCue(teleportSound); SetOpacity(0);
            SeedCamera();
        }
        public void TickIntroduction(float dt)
        {
            age += dt;
            SetOpacity(Mathf.SmoothStep(0, 1, Mathf.Clamp01((age - .15f) / materializeSeconds)));
        }
        void SeedCamera()
        {
            normalCamera = boss.Player.Camera.GetCamera();
            if (!normalCamera || !boss.cinematicCamera) return;
            cameraStart = normalCamera.transform.position; cameraRotation = normalCamera.transform.rotation;
            cameraFov = normalCamera.fieldOfView;
            boss.cinematicCamera.transform.SetPositionAndRotation(cameraStart, cameraRotation);
            boss.cinematicCamera.fieldOfView = cameraFov;
        }
        public void BeginShadowVictory()
        {
            SetOpacity(1); age = 0; WalkDistance = 0;
            walking = stopped = defeatPose = playerHeld = false;
            var route = boss.race;
            victoryProgress = route.route.Nearest(boss.transform.position, route.Progress);
            walkStart = boss.transform.position;
            var center=route.route.Sample(victoryProgress,out var road);victoryLane=Mathf.Clamp(Vector3.Dot(walkStart-center,road*Vector3.right),-2.7f,2.7f);
            sonicAnimatorSpeed = boss.Player.Animation.StateAnimator.Animator.speed;
            SeedCamera();
        }
        public void TickShadowVictory(float dt)
        {
            age += dt;
            var player = boss.Player;
            if (!defeatPose)
            {
                // The native Life callback happens before GeneralDamage enters FStateDamage.
                // Wait one frame, then use the existing state/clip with no custom bone motion.
                player.Rigidbody.isKinematic = false;
                player.StateMachine.SetState<FStateDamage>()?.SetState(DamageState.Dead);
                player.Animation.StateAnimator.TransitionToState("NearDamage", .1f);
                player.Input.PlayerInput.enabled = false;
                defeatPose = true;
            }
            if (!playerHeld && age >= .7f)
            {
                float d = boss.race.route.Nearest(player.transform.position, boss.race.PlayerProgress);
                if (boss.race.TryRoadPoint(d, -2.5f, out var p, out var r))
                {
                    player.Rigidbody.position = p + r * Vector3.up * .9f;
                    player.transform.SetPositionAndRotation(player.Rigidbody.position, r);
                }
                player.Rigidbody.linearVelocity = Vector3.zero; player.Rigidbody.angularVelocity = Vector3.zero;
                player.enabled = false; player.Rigidbody.isKinematic = true;
                playerHeld = true;
            }
            var animator = player.Animation.StateAnimator.Animator;
            if (playerHeld && animator.GetCurrentAnimatorStateInfo(0).IsName("NearDamage") && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .97f)
                animator.speed = 0;
            if (age >= 1.6f && age < 1.6f + victoryWalkSeconds && !stopped)
            {
                if (!walking)
                {
                    walking = true; boss.weapon.SetHand(false);
                    boss.PlayRace("Base Layer.Locomotion.caminata");
                }
                float speed = walkMetersPerCycle / Mathf.Max(.1f, walkClipSeconds);
                float next = victoryProgress + speed * dt;
                if (boss.race.TryRoadPoint(next, victoryLane, out var position, out var rotation))
                {
                    WalkDistance += Vector3.Distance(boss.transform.position, position);
                    victoryProgress = next;
                    boss.transform.SetPositionAndRotation(position, rotation);
                    boss.appearance.animator.SetFloat("PlaybackSpeed", 1);
                }
                else StopWalk();
            }
            else if (walking) StopWalk();
        }
        void StopWalk()
        {
            if (stopped) return; stopped = true;
            boss.PlayRace("Base Layer.Race.Presentation", 0);
        }
        public void BeginSonicVictory()
        {
            SetOpacity(1); SeedCamera();
            if (finalImpact)
            { finalImpact.transform.position = boss.transform.position + boss.transform.up; finalImpact.Play(true); }
            boss.PlayRace("Base Layer.Race.HitReaction", 0);
        }
        public bool UpdateCamera()
        {
            if (!boss.cinematicCamera || !boss.cinematicCamera.enabled || !boss.Player) return false;
            if (boss.State != LancelotBossState.Introduction && boss.State != LancelotBossState.Victory && boss.State != LancelotBossState.Defeated && boss.State != LancelotBossState.GameOver) return false;
            var camera = boss.cinematicCamera;
            var up = boss.transform.up; if (up.y < .8f) up = Vector3.up;
            var sonic = boss.Player.transform.position;
            float spread = Mathf.Clamp(Vector3.Distance(boss.transform.position, sonic), 3, 22);
            var focus = Vector3.Lerp(sonic, boss.transform.position, boss.State == LancelotBossState.Victory ? .65f : .5f) + up * .65f;
            boss.race.route.Sample(boss.race.Progress, out var roadRotation); // orientation from existing road
            var right = roadRotation * Vector3.right; var along = roadRotation * Vector3.forward;
            var separation=Vector3.ProjectOnPlane(boss.transform.position-sonic,up);
            var side=separation.sqrMagnitude>.1f?Vector3.Cross(up,separation).normalized:right;
            if(Vector3.Dot(side,right)<0)side=-side;
            var desired = focus + side * (spread * .75f + 3) + up * (1.5f + spread * .08f);
            CameraBlocked = false;
            if (Physics.SphereCast(focus, .25f, desired - focus, out var hit, Vector3.Distance(focus, desired), 1, QueryTriggerInteraction.Ignore))
            { desired = hit.point + hit.normal * .45f; CameraBlocked = true; }
            var rotation = Quaternion.LookRotation(focus - desired, up);
            float blend = boss.State==LancelotBossState.GameOver?1:Mathf.SmoothStep(0, 1, Mathf.Clamp01(boss.StateTime / cameraBlendSeconds));
            var position = Vector3.Lerp(cameraStart, desired, blend);
            var look = Quaternion.Slerp(cameraRotation, rotation, blend);
            float fov = Mathf.Lerp(cameraFov, 48, blend);
            if (boss.State == LancelotBossState.Introduction && boss.StateTime > introductionSeconds - cameraBlendSeconds && normalCamera)
            {
                float back = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(introductionSeconds - cameraBlendSeconds, introductionSeconds, boss.StateTime));
                position = Vector3.Lerp(position, normalCamera.transform.position, back);
                look = Quaternion.Slerp(look, normalCamera.transform.rotation, back); fov = Mathf.Lerp(fov, normalCamera.fieldOfView, back);
            }
            camera.transform.SetPositionAndRotation(position, look); camera.fieldOfView = fov;
            return true;
        }
        void LateUpdate()
        {
            if(!initialized||!leftFoot||!rightFoot)return;
            bool grounded=boss.State==LancelotBossState.Introduction||boss.State==LancelotBossState.Victory||boss.State==LancelotBossState.GameOver||boss.State==LancelotBossState.Vulnerable||boss.State==LancelotBossState.Hurt||(boss.race.Action==LancelotRaceAction.Skating&&boss.AnimationState=="Base Layer.Race.Presentation");
            var visual=boss.appearance.animator.transform;
            if(!grounded){if(fitted){visual.localPosition=visualLocal;fitted=false;}return;}
            visual.localPosition=visualLocal;
            var up=boss.transform.up;float low=Mathf.Min(Vector3.Dot(leftFoot.position-boss.transform.position,up),Vector3.Dot(rightFoot.position-boss.transform.position,up))-soleBelowFootBone;
            float correction=Mathf.Clamp(-low+.015f,-.6f,.6f);
            visual.position+=up*correction;fitted=true;
        }
        public void ResetPlayerAnimation()
        {
            if (boss.Player) boss.Player.Animation.StateAnimator.Animator.speed = sonicAnimatorSpeed;
            playerHeld = defeatPose = false;
        }
        void OnDestroy()
        {
            ResetPlayerAnimation();
            if (renderers != null) for (int i = 0; i < renderers.Length; i++) if (renderers[i])
            { renderers[i].forceRenderingOff = false; renderers[i].sharedMaterials = originals[i]; }
            foreach (var material in copies.Values) if (material) Destroy(material);
        }
    }
}

