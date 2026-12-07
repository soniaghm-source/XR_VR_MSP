using UnityEngine;

namespace Skyforge
{
    /// <summary>Spins and gently bobs an object (decoration).</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 degreesPerSecond = new Vector3(0, 40, 0);
        public float bob = 0.05f;
        Vector3 _start;
        void Start() => _start = transform.localPosition;
        void Update()
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
            transform.localPosition = _start + Vector3.up * Mathf.Sin(Time.time * 1.5f) * bob;
        }
    }
}
