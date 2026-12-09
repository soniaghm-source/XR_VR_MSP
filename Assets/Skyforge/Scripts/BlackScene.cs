using UnityEngine;

namespace Skyforge
{
    /// <summary>Waiting room for ride 2: pure black background.</summary>
    public class BlackScene : MonoBehaviour
    {
        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null) return;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            enabled = false;
        }
    }
}
