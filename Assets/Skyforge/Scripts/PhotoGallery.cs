using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>
    /// Photo room: sends the ride photo to the group's kiosk.
    /// IF a photo was taken -> it goes on the kiosk (number 2081) ; ELSE -> a message asks to ride first.
    /// </summary>
    public class PhotoGallery : MonoBehaviour
    {
        public PhotoKiosk borne;
        public Text panneau;
        public Text score;

        void Awake()
        {
            // Photo numbers (2081...) in white on the kiosk screen
            if (borne != null && borne.screenLabels != null)
                foreach (var l in borne.screenLabels) if (l != null) l.color = Color.white;
            if (score != null) score.text = Loc.F("FINAL SCORE: {0}", PhotoStore.Score);
            if (PhotoStore.Photo != null && borne != null && borne.photos != null && borne.photos.Length > 0)
            {
                var tex = PhotoStore.Photo;
                borne.photos[0] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                if (panneau != null) panneau.text = Loc.F("Your photo number: {0}\nType it on the kiosk keypad, then OK to print it", borne.startNumber);
            }
            else if (panneau != null)
            {
                panneau.text = Loc.T("No photo yet: take the ride first!");
            }
        }
    }
}
