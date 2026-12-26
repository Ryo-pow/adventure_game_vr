using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace StarwindVR
{
    public static class XRUtil
    {
        static readonly List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
        static readonly List<XRInputSubsystem> inputs = new List<XRInputSubsystem>();

        public static bool FloorTracking { get; private set; }

        /// <summary>ヘッドセットで実行中か（Quest 実機 / Quest Link）。</summary>
        public static bool IsRunning()
        {
            displays.Clear();
            SubsystemManager.GetSubsystems(displays);
            foreach (var d in displays)
                if (d.running) return true;
            return false;
        }

        /// <summary>床基準のトラッキングにする（身長が自動で反映される）。</summary>
        public static void TrySetFloorOrigin()
        {
            inputs.Clear();
            SubsystemManager.GetSubsystems(inputs);
            foreach (var s in inputs)
            {
                if (s.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor)) FloorTracking = true;
            }
        }

        /// <summary>コントローラーを振動させる。</summary>
        public static void Haptic(bool left, float amplitude, float duration)
        {
            var c = left ? UnityEngine.InputSystem.XR.XRController.leftHand : UnityEngine.InputSystem.XR.XRController.rightHand;
            if (c is UnityEngine.InputSystem.XR.XRControllerWithRumble rumble)
            {
                rumble.SendImpulse(amplitude, duration);
                return;
            }
            var dev = InputDevices.GetDeviceAtXRNode(left ? XRNode.LeftHand : XRNode.RightHand);
            if (dev.isValid && dev.TryGetHapticCapabilities(out var caps) && caps.supportsImpulse)
                dev.SendHapticImpulse(0, amplitude, duration);
        }
    }
}
