using System.Collections.Generic;
using UnityEngine.XR;

namespace Skyforge
{
    /// <summary>Makes both Quest controllers vibrate (amplitude 0..1, duration in seconds).</summary>
    public static class Vibration
    {
        static readonly List<InputDevice> Manettes = new List<InputDevice>();

        public static void Vibrer(float amplitude, float duree)
        {
            Manettes.Clear();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, Manettes);
            foreach (var m in Manettes)
                if (m.TryGetHapticCapabilities(out var cap) && cap.supportsImpulse)
                    m.SendHapticImpulse(0u, UnityEngine.Mathf.Clamp01(amplitude), duree);
        }
    }
}
