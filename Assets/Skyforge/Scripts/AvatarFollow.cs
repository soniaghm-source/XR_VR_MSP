using UnityEngine;

namespace Skyforge
{
    /// <summary>
    /// Puts the player's avatar on the player's head during the ride.
    /// The avatar is on a layer hidden from the player's own view, but the photo camera sees it.
    /// </summary>
    public class AvatarFollow : MonoBehaviour
    {
        public const int CoucheAvatar = 29;
        Camera _cam;

        void LateUpdate()
        {
            if (_cam == null)
            {
                _cam = Camera.main;
                if (_cam == null) return;
                _cam.cullingMask &= ~(1 << CoucheAvatar);
            }
            transform.position = _cam.transform.position;
            transform.rotation = Quaternion.Euler(0, _cam.transform.eulerAngles.y, 0);
        }
    }
}
