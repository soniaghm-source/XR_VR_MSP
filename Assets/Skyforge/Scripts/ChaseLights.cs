using UnityEngine;

namespace Skyforge
{
    /// <summary>Theme-park marquee: light bulbs that chase around the sign.</summary>
    public class ChaseLights : MonoBehaviour
    {
        public Renderer[] ampoules;
        public Material allume, eteint;
        public float periode = 0.14f;
        int _pas;
        float _t;

        void Update()
        {
            _t += Time.deltaTime;
            if (_t < periode) return;
            _t = 0f;
            _pas = (_pas + 1) % 3;
            for (int i = 0; i < ampoules.Length; i++)
                if (ampoules[i] != null) ampoules[i].sharedMaterial = (i % 3 == _pas) ? eteint : allume;
        }
    }
}
