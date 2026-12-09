using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Skyforge
{
    /// <summary>
    /// Makes the photos printed by the group's kiosk grabbable once they have slid out of the slot.
    /// (The kiosk creates objects named "PrintedPhoto_xxxx".)
    /// </summary>
    public class PrintedPhotoGrab : MonoBehaviour
    {
        public float attenteFinImpression = 1.6f;
        readonly Dictionary<GameObject, float> _vues = new Dictionary<GameObject, float>();
        float _prochain;

        void Update()
        {
            if (Time.time < _prochain) return;
            _prochain = Time.time + 0.2f;
            foreach (var c in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
            {
                var go = c.gameObject;
                if (!go.name.StartsWith("PrintedPhoto_") || go.GetComponent<XRGrabInteractable>() != null) continue;
                if (!_vues.TryGetValue(go, out float t0)) { _vues[go] = Time.time; continue; }
                // IF the print has finished sliding out -> it becomes grabbable ; ELSE wait
                if (Time.time - t0 >= attenteFinImpression) RendreAttrapable(go);
            }
        }

        static void RendreAttrapable(GameObject go)
        {
            // Back side, so the photo is visible from both sides when held
            var dos = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(dos.GetComponent<Collider>());
            dos.name = "Dos";
            dos.transform.SetParent(go.transform, false);
            dos.transform.localRotation = Quaternion.Euler(0, 180, 0);
            dos.GetComponent<Renderer>().sharedMaterial = go.GetComponent<Renderer>().sharedMaterial;

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            var grab = go.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
            grab.throwOnDetach = false;
            grab.useDynamicAttach = true;
            // Once released, it falls (you can put it down or drop it)
            grab.selectExited.AddListener(_ => { rb.isKinematic = false; rb.useGravity = true; });
            SkyforgeAudio.PlayAt(SoundType.Bip, go.transform.position, 0.5f);
        }
    }
}
