using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace StarwindVR
{
    /// <summary>
    /// プレイヤー（頭・両手・移動）。
    /// ヘッドセットが無いときは自動でデスクトップモード（WASD + マウス）になり、エディタでそのままテストできる。
    /// </summary>
    public class VRRig : MonoBehaviour
    {
        public const float MoveSpeed = 3f;
        public const float SnapAngle = 45f;

        public Transform CameraOffset { get; private set; }
        public Transform Head { get; private set; }
        public Transform LeftHand { get; private set; }
        public Transform RightHand { get; private set; }
        public Camera Cam { get; private set; }
        public CharacterController Body { get; private set; }
        public Sword Sword { get; private set; }
        public Shield Shield { get; private set; }
        public HeroBody HeroBody { get; private set; }
        public bool XRActive { get; private set; }

        /// <summary>会話中・やられ中などに移動や魔法を止める。</summary>
        public bool InputLocked;

        float slowUntil;
        /// <summary>くもの糸などで、しばらく足がおそくなる。</summary>
        public void Slow(float seconds) => slowUntil = Time.time + seconds;
        public void ClearSlow() => slowUntil = 0f;

        float xrCheckTimer;
        float verticalVel;
        bool snapReady = true;
        float desktopPitch;
        bool swinging;

        // デスクトップモード時の手の位置（頭からの相対）
        static readonly Vector3 DeskRightPos = new Vector3(0.28f, -0.32f, 0.45f);
        static readonly Vector3 DeskRightRot = new Vector3(-60f, 0f, 0f);
        static readonly Vector3 DeskLeftRest = new Vector3(-0.3f, -0.38f, 0.38f);
        static readonly Vector3 DeskLeftRestRot = new Vector3(135f, 0f, 0f);
        static readonly Vector3 DeskLeftGuard = new Vector3(-0.05f, -0.12f, 0.38f);
        static readonly Vector3 DeskLeftGuardRot = new Vector3(90f, 0f, 0f);

        public static VRRig Create(Vector3 groundPos, float yaw)
        {
            var root = new GameObject("PlayerRig");
            root.transform.SetPositionAndRotation(groundPos, Quaternion.Euler(0f, yaw, 0f));
            var rig = root.AddComponent<VRRig>();
            rig.Build();
            return rig;
        }

        void Build()
        {
            Body = gameObject.AddComponent<CharacterController>();
            Body.height = 1.7f;
            Body.radius = 0.25f;
            Body.skinWidth = 0.04f;
            Body.stepOffset = 0.4f;
            Body.slopeLimit = 50f;
            Body.center = new Vector3(0f, 0.89f, 0f);

            CameraOffset = new GameObject("CameraOffset").transform;
            CameraOffset.SetParent(transform, false);

            // --- 頭（カメラ） ---
            var headGO = new GameObject("Head");
            headGO.SetActive(false);
            headGO.transform.SetParent(CameraOffset, false);
            headGO.tag = "MainCamera";
            Cam = headGO.AddComponent<Camera>();
            Cam.nearClipPlane = 0.05f;
            Cam.farClipPlane = 260f;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = World.SkyColor;
            headGO.AddComponent<AudioListener>();
            AddPoseDriver(headGO, "<XRHMD>/centerEyePosition", "<XRHMD>/centerEyeRotation");
            headGO.SetActive(true);
            Head = headGO.transform;

            var hurt = new GameObject("Hurtbox");
            hurt.transform.SetParent(Head, false);
            var sc = hurt.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = 0.22f;
            hurt.AddComponent<PlayerHurtbox>();

            // --- 両手 ---
            LeftHand = CreateHand("LeftHand", "{LeftHand}", true);
            RightHand = CreateHand("RightHand", "{RightHand}", false);

            Sword = Sword.Create(RightHand, 0);
            Shield = Shield.Create(LeftHand, 0);
            gameObject.AddComponent<MagicCaster>();

            UpdateXRState(true);
            HeroBody = HeroBody.Create(this);
        }

        Transform CreateHand(string name, string usage, bool left)
        {
            var go = new GameObject(name);
            go.SetActive(false);
            go.transform.SetParent(CameraOffset, false);
            AddPoseDriver(go, $"<XRController>{usage}/devicePosition", $"<XRController>{usage}/deviceRotation");
            go.SetActive(true);
            var model = ModelFactory.Gauntlet(left);
            model.transform.SetParent(go.transform, false);
            return go.transform;
        }

        static void AddPoseDriver(GameObject go, string posPath, string rotPath)
        {
            var tpd = go.AddComponent<TrackedPoseDriver>();
            tpd.trackingType = TrackedPoseDriver.TrackingType.RotationAndPosition;
            tpd.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
            var pos = new InputAction(name: go.name + "Pos", binding: posPath, expectedControlType: "Vector3");
            var rot = new InputAction(name: go.name + "Rot", binding: rotPath, expectedControlType: "Quaternion");
            tpd.positionInput = new InputActionProperty(pos);
            tpd.rotationInput = new InputActionProperty(rot);
            pos.Enable();
            rot.Enable();
        }

        void UpdateXRState(bool force)
        {
            bool xr = XRUtil.IsRunning();
            if (xr == XRActive && !force) return;
            XRActive = xr;
            if (xr)
            {
                XRUtil.TrySetFloorOrigin();
                CameraOffset.localPosition = new Vector3(0f, XRUtil.FloorTracking ? 0f : 1.6f, 0f);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                CameraOffset.localPosition = Vector3.zero;
                Head.localPosition = new Vector3(0f, 1.6f, 0f);
                Head.localRotation = Quaternion.identity;
                desktopPitch = 0f;
            }
        }

        void Update()
        {
            xrCheckTimer -= Time.deltaTime;
            if (xrCheckTimer <= 0f)
            {
                xrCheckTimer = 1f;
                UpdateXRState(false);
            }

            if (!XRActive) DesktopUpdate();
            Locomotion();
        }

        void Locomotion()
        {
            if (!Body.enabled) return;
            float dt = Time.deltaTime;

            // 体（当たり判定）を頭の位置に合わせる（ルームスケールで歩いても追従）
            Vector3 headLocal = transform.InverseTransformPoint(Head.position);
            float h = Mathf.Clamp(headLocal.y, 1.0f, 2.0f);
            Body.height = h;
            Body.center = new Vector3(headLocal.x, h * 0.5f + Body.skinWidth, headLocal.z);

            Vector2 mv = InputLocked ? Vector2.zero : GameInput.Move.ReadValue<Vector2>();
            Vector3 fwd = Head.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) fwd = transform.forward;
            fwd.Normalize();
            var right = new Vector3(fwd.z, 0f, -fwd.x);
            Vector3 vel = (fwd * mv.y + right * mv.x) * (Time.time < slowUntil ? MoveSpeed * 0.45f : MoveSpeed);

            if (Body.isGrounded && verticalVel < 0f) verticalVel = -1f;
            else verticalVel += Physics.gravity.y * dt;
            vel.y = verticalVel;
            Body.Move(vel * dt);

            // スナップターン（酔いにくい）
            if (XRActive && !InputLocked)
            {
                float tx = GameInput.Turn.ReadValue<Vector2>().x;
                if (snapReady && Mathf.Abs(tx) > 0.7f)
                {
                    transform.RotateAround(Head.position, Vector3.up, Mathf.Sign(tx) * SnapAngle);
                    snapReady = false;
                }
                else if (Mathf.Abs(tx) < 0.3f)
                {
                    snapReady = true;
                }
            }
        }

        void DesktopUpdate()
        {
            var mouse = Mouse.current;
            var kb = Keyboard.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                if (kb != null && kb.escapeKey.wasPressedThisFrame)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                if (Cursor.lockState == CursorLockMode.Locked && !InputLocked)
                {
                    Vector2 d = mouse.delta.ReadValue() * 0.12f;
                    transform.Rotate(0f, d.x, 0f);
                    desktopPitch = Mathf.Clamp(desktopPitch - d.y, -80f, 80f);
                }
            }
            Head.localPosition = new Vector3(0f, 1.6f, 0f);
            Head.localRotation = Quaternion.Euler(desktopPitch, 0f, 0f);

            if (!swinging)
            {
                RightHand.SetPositionAndRotation(Head.TransformPoint(DeskRightPos), Head.rotation * Quaternion.Euler(DeskRightRot));
                if (GameInput.DesktopSwing.WasPressedThisFrame() && Cursor.lockState == CursorLockMode.Locked)
                    StartCoroutine(DesktopSwing());
            }

            bool guard = GameInput.DesktopShield.IsPressed();
            Vector3 lp = guard ? DeskLeftGuard : DeskLeftRest;
            Quaternion lr = Quaternion.Euler(guard ? DeskLeftGuardRot : DeskLeftRestRot);
            float k = 1f - Mathf.Exp(-20f * Time.deltaTime);
            LeftHand.SetPositionAndRotation(
                Vector3.Lerp(LeftHand.position, Head.TransformPoint(lp), k),
                Quaternion.Slerp(LeftHand.rotation, Head.rotation * lr, k));
        }

        /// <summary>デスクトップ用：マウスクリックで剣を振るアニメーション（実際に手を動かすので当たり判定はVRと同じ）。</summary>
        IEnumerator DesktopSwing()
        {
            swinging = true;
            Vector3 p0 = new Vector3(0.38f, 0.05f, 0.3f), p1 = new Vector3(-0.2f, -0.35f, 0.55f);
            Quaternion r0 = Quaternion.Euler(-100f, 30f, -20f), r1 = Quaternion.Euler(20f, -40f, 10f);
            float t = 0f;
            while (t < 0.07f)
            {
                t += Time.deltaTime;
                float k = t / 0.07f;
                RightHand.SetPositionAndRotation(Head.TransformPoint(Vector3.Lerp(DeskRightPos, p0, k)),
                    Head.rotation * Quaternion.Slerp(Quaternion.Euler(DeskRightRot), r0, k));
                yield return null;
            }
            t = 0f;
            while (t < 0.16f)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / 0.16f);
                RightHand.SetPositionAndRotation(Head.TransformPoint(Vector3.Lerp(p0, p1, k)), Head.rotation * Quaternion.Slerp(r0, r1, k));
                yield return null;
            }
            t = 0f;
            while (t < 0.18f)
            {
                t += Time.deltaTime;
                float k = t / 0.18f;
                RightHand.SetPositionAndRotation(Head.TransformPoint(Vector3.Lerp(p1, DeskRightPos, k)),
                    Head.rotation * Quaternion.Slerp(r1, Quaternion.Euler(DeskRightRot), k));
                yield return null;
            }
            swinging = false;
        }

        /// <summary>頭の位置が groundPos の真上に来るように、指定の向きでワープする。</summary>
        public void TeleportTo(Vector3 groundPos, float yaw)
        {
            Body.enabled = false;
            transform.RotateAround(Head.position, Vector3.up, yaw - Head.eulerAngles.y);
            Vector3 offset = Head.position - transform.position;
            offset.y = 0f;
            transform.position = groundPos - offset;
            Body.enabled = true;
            verticalVel = 0f;
        }

        /// <summary>結界や世界の端から押し戻す。</summary>
        public void Push(Vector3 delta)
        {
            delta.y = 0f;
            if (Body.enabled) Body.Move(delta);
            else transform.position += delta;
        }
    }

    /// <summary>敵の飛び道具が当たる場所（頭）。</summary>
    public class PlayerHurtbox : MonoBehaviour { }
}
