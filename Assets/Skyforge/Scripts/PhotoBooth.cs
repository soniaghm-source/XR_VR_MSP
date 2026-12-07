using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>
    /// Zone photo finale : prend une capture depuis la caméra photo et l'affiche avec le score.
    /// IF / THEN / ELSE : SI le trajet est terminé -> photo ; SINON -> message d'attente.
    /// </summary>
    public class PhotoBooth : MonoBehaviour
    {
        public Camera cameraPhoto;
        public Renderer cadrePhoto;
        public Text texteScore;
        public RideController trajet;
        public Light flash;
        public int largeur = 1024, hauteur = 640;

        public Texture2D DernierePhoto { get; private set; }
        public string DernierFichier { get; private set; }

        public void PrendrePhoto()
        {
            if (trajet != null && !trajet.TrajetTermine)
            {
                if (texteScore != null) texteScore.text = "Attendez la fin du vol !";
                SkyforgeAudio.PlayAt(SoundType.Erreur, transform.position, 0.6f);
                return;
            }

            var rt = RenderTexture.GetTemporary(largeur, hauteur, 24);
            var ancienne = cameraPhoto.targetTexture;
            cameraPhoto.targetTexture = rt;
            cameraPhoto.Render();
            var actif = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(largeur, hauteur, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, largeur, hauteur), 0, 0);
            tex.Apply();
            RenderTexture.active = actif;
            cameraPhoto.targetTexture = ancienne;
            RenderTexture.ReleaseTemporary(rt);

            DernierePhoto = tex;
            if (cadrePhoto != null)
            {
                var mat = cadrePhoto.material;
                mat.SetTexture("_BaseMap", tex);
                mat.SetColor("_BaseColor", Color.white);
            }

            int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
            if (texteScore != null) texteScore.text = $"SKYFORGE — MISSION ASTER\nSCORE FINAL : {score}";

            try
            {
                DernierFichier = Path.Combine(Application.persistentDataPath, $"skyforge_photo_{System.DateTime.Now:yyyyMMdd_HHmmss}.png");
                File.WriteAllBytes(DernierFichier, tex.EncodeToPNG());
                Debug.Log("[Skyforge] Photo enregistrée : " + DernierFichier);
            }
            catch (System.Exception e) { Debug.LogWarning("[Skyforge] Photo non enregistrée : " + e.Message); }

            SkyforgeAudio.PlayAt(SoundType.Obturateur, transform.position, 1f);
            if (flash != null) StartCoroutine(Flash());
        }

        System.Collections.IEnumerator Flash()
        {
            flash.enabled = true;
            yield return new WaitForSeconds(0.12f);
            flash.enabled = false;
        }
    }
}
