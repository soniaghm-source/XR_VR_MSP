using UnityEngine;

namespace Skyforge
{
    /// <summary>
    /// Swings the giant robot's arm back and forth (around the shoulder pivot)
    /// so it passes in front of the targets and blocks shots.
    /// </summary>
    public class RobotArmSwing : MonoBehaviour
    {
        [Tooltip("Arm angle range in degrees (0 = arm straight up, 110 = arm pointing out sideways and a bit down).")]
        public float angleMin = -5f;
        public float angleMax = 110f;
        [Tooltip("Seconds for a full swing (there and back).")]
        public float period = 3.2f;

        void Update()
        {
            float k = (Mathf.Sin(Time.time * 2f * Mathf.PI / period) + 1f) * 0.5f;
            transform.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Lerp(angleMin, angleMax, k));
        }
    }
}
