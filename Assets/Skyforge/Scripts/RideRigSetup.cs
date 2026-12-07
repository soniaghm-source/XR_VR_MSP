using UnityEngine;

namespace Skyforge
{
    /// <summary>
    /// Dans le véhicule, on désactive les déplacements libres (marche, téléportation, gravité)
    /// pour que le joueur reste assis. Le snap turn reste actif.
    /// </summary>
    public class RideRigSetup : MonoBehaviour
    {
        public string[] locomotionsADesactiver = { "Move", "Teleportation", "Gravity", "Jump", "Climb", "Climb Teleport", "Grab Move" };

        void Awake()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (System.Array.IndexOf(locomotionsADesactiver, t.name) >= 0 && t.parent != null && t.parent.name == "Locomotion")
                    t.gameObject.SetActive(false);
            var cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
        }
    }
}
