using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>
    /// End of the ride: a giant planet appears, the player has 5 seconds to hit it as many times as possible.
    /// Then an automatic photo is taken and the EXIT button appears.
    /// </summary>
    public class FinalChallenge : MonoBehaviour
    {
        public Transform planete;
        public Text ecran;
        public Text ecranInfo;
        public float duree = 5f;
        public int pointsParTir = 25;
        public Camera cameraPhoto;
        public Light flash;
        public GameObject boutonSortie;
        public int largeur = 1024, hauteur = 640;

        [Header("Secret level")]
        public int tirsSecret = 80;
        public RideController ride;
        public Transform cadenas;        // padlock that appears when the secret level is unlocked
        public Transform anseCadenas;    // its shackle (opens)
        public Transform vehicule;       // the photo camera is placed relative to the shuttle
        public bool SecretDebloque { get; private set; }

        public bool EnCours { get; private set; }
        public int Tirs { get; private set; }

        void OnEnable() => StartCoroutine(Defi());

        public void Touche()
        {
            if (!EnCours) return;
            Tirs++;
            if (ScoreManager.Instance != null) ScoreManager.Instance.Bonus(pointsParTir);
        }

        IEnumerator Defi()
        {
            Vector3 taille = planete.localScale;
            planete.localScale = Vector3.zero;
            for (float t = 0; t < 1f; t += Time.deltaTime)
            {
                planete.localScale = taille * Mathf.SmoothStep(0, 1, t);
                yield return null;
            }
            planete.localScale = taille;

            for (int i = 3; i > 0; i--)
            {
                Ecrire(Loc.F("SHOOT THE PLANET!\n{0}", i));
                SkyforgeAudio.PlayAt(SoundType.Bip, planete.position, 1f);
                yield return new WaitForSeconds(1f);
            }
            Ecrire(Loc.T("GO!"));
            SkyforgeAudio.PlayAt(SoundType.Validation, planete.position, 1f);
            EnCours = true;
            float reste = duree;
            while (reste > 0f)
            {
                reste -= Time.deltaTime;
                Ecrire(Loc.F("{0} s\nHits: {1}", Mathf.Max(0, reste).ToString("0.0"), Tirs));
                yield return null;
            }
            EnCours = false;

            // IF the player hit the planet at least 100 times -> secret level ; ELSE -> normal end
            if (Tirs >= tirsSecret && ride != null)
            {
                yield return DebloquerSecret(taille);
                while (!ride.SecretTermine) yield return null;
                yield return new WaitForSeconds(1f);
            }
            else
            {
                Ecrire(Loc.F("TIME'S UP!\n{0} hits = +{1} points", Tirs, Tirs * pointsParTir));
                yield return new WaitForSeconds(1.5f);

                // The planet explodes
                SkyforgeAudio.PlayAt(SoundType.Explosion, planete.position, 1f);
                for (float t = 0; t < 0.6f; t += Time.deltaTime)
                {
                    planete.localScale = taille * (1f - t / 0.6f);
                    yield return null;
                }
                planete.gameObject.SetActive(false);
            }

            // Automatic photo
            Ecrire(Loc.T("SMILE!"));
            CompanionDrone.Signaler(CompanionDrone.Ligne.Bravo);
            if (ecranInfo != null) ecranInfo.text = Loc.T("SMILE!");
            yield return new WaitForSeconds(1.5f);
            PrendrePhoto();
            if (ecran != null) ecran.text = "";
            if (ecranInfo != null) ecranInfo.text = Loc.F("Photo taken! Accuracy: {0}%\nPress EXIT to get off the ride", ScoreManager.Instance != null ? ScoreManager.Instance.Precision : 0);
            if (boutonSortie != null) boutonSortie.SetActive(true);
        }

        /// <summary>Slow motion, the planet breaks apart, a padlock unlocks: "LEVEL UNLOCKED!", then the secret track.</summary>
        IEnumerator DebloquerSecret(Vector3 taille)
        {
            SecretDebloque = true;
            Ecrire(Loc.F("{0} HITS!!!", Tirs));
            // Slow motion
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime) { Time.timeScale = Mathf.Lerp(1f, 0.25f, t / 0.5f); yield return null; }
            Time.timeScale = 0.25f;

            // The planet breaks into pieces that fly away
            var rendu = planete.GetComponentInChildren<Renderer>();
            Material mat = rendu != null ? rendu.sharedMaterial : null;
            SkyforgeAudio.PlayAt(SoundType.Explosion, planete.position, 1f);
            float rayon = taille.x * 5.5f;
            var morceaux = new Transform[40];
            var vitesses = new Vector3[40];
            for (int i = 0; i < morceaux.Length; i++)
            {
                var m = GameObject.CreatePrimitive(i % 2 == 0 ? PrimitiveType.Sphere : PrimitiveType.Cube);
                Destroy(m.GetComponent<Collider>());
                if (mat != null) m.GetComponent<Renderer>().sharedMaterial = mat;
                Vector3 dir = Random.onUnitSphere;
                m.transform.position = planete.position + dir * rayon * 0.6f;
                m.transform.localScale = Vector3.one * Random.Range(1f, 3.2f);
                m.transform.rotation = Random.rotation;
                morceaux[i] = m.transform;
                vitesses[i] = dir * Random.Range(10f, 28f);
            }
            planete.gameObject.SetActive(false);
            // The pieces fly away for a while before the padlock appears
            for (float t = 0; t < 3.5f; t += Time.unscaledDeltaTime)
            {
                for (int i = 0; i < morceaux.Length; i++)
                {
                    morceaux[i].position += vitesses[i] * Time.deltaTime;
                    morceaux[i].Rotate(90f * Time.deltaTime, 140f * Time.deltaTime, 0);
                }
                if (t < 1.5f && Random.value < 0.08f) SkyforgeAudio.PlayAt(SoundType.Explosion, planete.position + Random.insideUnitSphere * rayon, 0.6f);
                yield return null;
            }

            // The padlock appears and unlocks
            if (cadenas != null)
            {
                cadenas.gameObject.SetActive(true);
                Vector3 e = cadenas.localScale;
                for (float t = 0; t < 0.6f; t += Time.unscaledDeltaTime) { cadenas.localScale = e * Mathf.SmoothStep(0, 1, t / 0.6f); yield return null; }
                cadenas.localScale = e;
                Ecrire(Loc.T("LEVEL UNLOCKED!"));
                yield return new WaitForSecondsRealtime(0.6f);
                SkyforgeAudio.PlayAt(SoundType.Validation, cadenas.position, 1f);
                if (anseCadenas != null)
                {
                    Vector3 p0 = anseCadenas.localPosition; Quaternion r0 = anseCadenas.localRotation;
                    for (float t = 0; t < 0.8f; t += Time.unscaledDeltaTime)
                    {
                        float k = Mathf.SmoothStep(0, 1, t / 0.8f);
                        anseCadenas.localPosition = p0 + Vector3.up * 0.9f * k;
                        anseCadenas.localRotation = r0 * Quaternion.Euler(0, 100f * k, 0);
                        yield return null;
                    }
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            // Planet destroyed -> padlock -> padlock unlocked -> the pink rails appear
            if (ride.railsSecret != null) ride.railsSecret.SetActive(true);
            SkyforgeAudio.PlayAt(SoundType.Souffle, cadenas != null ? cadenas.position : planete.position, 1f);
            yield return new WaitForSecondsRealtime(1.2f);
            // Back to normal speed, the padlock and the pieces fly away, the rails go on
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime) { Time.timeScale = Mathf.Lerp(0.25f, 1f, t / 0.5f); yield return null; }
            Time.timeScale = 1f;
            foreach (var m in morceaux) if (m != null) Destroy(m.gameObject);
            if (cadenas != null)
            {
                Vector3 e = cadenas.localScale;
                for (float t = 0; t < 0.4f; t += Time.deltaTime) { cadenas.localScale = e * (1f - t / 0.4f); yield return null; }
                cadenas.gameObject.SetActive(false);
            }
            Ecrire("");
            ride.LancerNiveauSecret();
        }

        void OnDisable() { if (SecretDebloque) Time.timeScale = 1f; }

        void PrendrePhoto()
        {
            if (vehicule != null && cameraPhoto != null)
            {
                // Always in front of the shuttle, looking at the player (works on both tracks)
                cameraPhoto.transform.position = vehicule.TransformPoint(new Vector3(0.6f, 2.0f, 2.4f));
                cameraPhoto.transform.LookAt(vehicule.TransformPoint(new Vector3(0, 1.1f, -0.35f)), vehicule.up);
                if (flash != null) flash.transform.position = cameraPhoto.transform.position + vehicule.up * 0.3f;
            }
            PhotoStore.Score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
            if (ScoreManager.Instance != null) ScoreManager.Instance.SauverRecord();
            if (cameraPhoto == null) return;
            var rt = RenderTexture.GetTemporary(largeur, hauteur, 24);
            cameraPhoto.targetTexture = rt;
            cameraPhoto.Render();
            var actif = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(largeur, hauteur, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, largeur, hauteur), 0, 0);
            tex.Apply();
            RenderTexture.active = actif;
            cameraPhoto.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            PhotoStore.Photo = tex;
            SkyforgeAudio.PlayAt(SoundType.Obturateur, cameraPhoto.transform.position, 1f);
            if (flash != null) StartCoroutine(Flash());
        }

        IEnumerator Flash()
        {
            flash.enabled = true;
            yield return new WaitForSeconds(0.15f);
            flash.enabled = false;
        }

        void Ecrire(string t) { if (ecran != null) ecran.text = t; }
    }
}
