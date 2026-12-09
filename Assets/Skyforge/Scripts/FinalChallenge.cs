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

            // Automatic photo
            Ecrire(Loc.T("SMILE!"));
            CompanionDrone.Signaler(CompanionDrone.Ligne.Bravo);
            if (ecranInfo != null) ecranInfo.text = Loc.T("SMILE!");
            yield return new WaitForSeconds(1.5f);
            PrendrePhoto();
            if (ecran != null) ecran.text = "";
            if (ecranInfo != null) ecranInfo.text = Loc.T("Photo taken!\nPress EXIT to get off the ride");
            if (boutonSortie != null) boutonSortie.SetActive(true);
        }

        void PrendrePhoto()
        {
            PhotoStore.Score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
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
