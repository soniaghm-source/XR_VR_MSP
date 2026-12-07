using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Skyforge
{
    /// <summary>Charge une scène (appelé par les boutons Embarquer / Retour).</summary>
    public class SceneLoader : MonoBehaviour
    {
        public float delai = 0.8f;
        bool _enCours;

        public void ChargerScene(string nomScene)
        {
            if (_enCours) return;
            _enCours = true;
            StartCoroutine(Charger(nomScene));
        }

        IEnumerator Charger(string nomScene)
        {
            var cam = Camera.main;
            SkyforgeAudio.PlayAt(SoundType.Souffle, cam != null ? cam.transform.position : transform.position, 0.6f);
            yield return new WaitForSeconds(delai);
            SceneManager.LoadScene(nomScene);
        }
    }
}
