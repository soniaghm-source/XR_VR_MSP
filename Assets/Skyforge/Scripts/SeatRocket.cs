using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>
    /// Glowing cinema seat in the photo room. IF the player sits on it (head above the seat)
    /// -> the seat detaches, the ceiling hatch opens and it flies up like a rocket to the next ride ;
    /// ELSE the seat just keeps glowing to attract the player.
    /// </summary>
    public class SeatRocket : MonoBehaviour
    {
        public Transform siege;              // the part that flies
        public Transform trappe;             // ceiling hatch
        public Vector3 ouvertureTrappe = new Vector3(0, 0, 1.8f);
        public GameObject[] flammes;
        public Light halo;
        public Text panneau;
        public string sceneSuivante = "Skyforge_Manege2";
        public float rayon = 0.55f;
        public float hauteurVol = 14f;

        bool _parti;

        void Start() { foreach (var f in flammes) if (f != null) f.SetActive(false); }

        void Update()
        {
            if (_parti) return;
            if (halo != null) halo.intensity = 2f + Mathf.Sin(Time.time * 3f) * 1.2f;
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 d = cam.transform.position - siege.position; d.y = 0;
            if (d.magnitude < rayon) StartCoroutine(Decoller(cam));
        }

        IEnumerator Decoller(Camera cam)
        {
            _parti = true;
            // Attach the player to the seat (no more walking)
            Transform rig = cam.transform.root;
            rig.gameObject.AddComponent<RideRigSetup>();
            Vector3 d = siege.position - cam.transform.position; d.y = 0;
            rig.position += d;
            rig.SetParent(siege, true);

            Vector3 depart = siege.position;
            for (int i = 3; i > 0; i--)
            {
                if (panneau != null) panneau.text = Loc.F("HOLD ON TIGHT!\n{0}", i);
                SkyforgeAudio.PlayAt(SoundType.Bip, siege.position, 0.8f);
                Vibration.Vibrer(0.25f + 0.2f * (3 - i), 0.25f); // a pulse on each count, stronger and stronger
                for (float t = 0; t < 1f; t += Time.deltaTime)
                {
                    siege.position = depart + Random.insideUnitSphere * 0.01f * (4 - i);
                    if (i == 1) Vibration.Vibrer(0.35f, 0.1f); // engines warming up
                    if (trappe != null && i == 2) trappe.localPosition += ouvertureTrappe * Time.deltaTime;
                    yield return null;
                }
            }
            siege.position = depart;
            if (panneau != null) panneau.text = Loc.T("LIFT-OFF!");
            foreach (var f in flammes) if (f != null) f.SetActive(true);
            SkyforgeAudio.PlayAt(SoundType.Souffle, siege.position, 1f);

            float v = 0f, h = 0f, son = 0f;
            while (h < hauteurVol)
            {
                v = Mathf.Min(v + 2.2f * Time.deltaTime, 6f);
                h += v * Time.deltaTime;
                siege.position = depart + Vector3.up * h + Random.insideUnitSphere * 0.006f;
                foreach (var f in flammes) if (f != null) f.transform.localScale = new Vector3(1f, 0.8f + Random.value * 0.5f, 1f);
                Vibration.Vibrer(0.6f + 0.4f * (v / 6f), 0.1f); // lift-off: strong rumble
                son -= Time.deltaTime;
                if (son <= 0f) { son = 0.6f; SkyforgeAudio.PlayAt(SoundType.Souffle, siege.position, 0.8f); }
                yield return null;
            }
            Vibration.Vibrer(0f, 0.01f);
            rig.SetParent(null, true);
            SceneManager.LoadScene(sceneSuivante);
        }
    }
}
