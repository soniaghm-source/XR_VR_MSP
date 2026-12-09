using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>
    /// Lecteur de ticket — logique IF / THEN / ELSE :
    ///   SI un ticket valide est posé sur le lecteur  -> ALORS la barrière s'ouvre + son de validation + voyant vert
    ///   SINON (objet quelconque ou ticket périmé)    -> bip d'erreur + voyant rouge
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TicketReader : MonoBehaviour
    {
        public Gate barriere;
        public Renderer voyant;
        public Material matVoyantAttente, matVoyantOk, matVoyantErreur;
        public Text ecran;
        public SpatialSound sonValidation, sonErreur;

        public int NbRefus { get; private set; }
        float _retourAttente = -1f;

        void Start() => Afficher(Loc.T("PLACE YOUR TICKET HERE"), matVoyantAttente);

        void OnTriggerEnter(Collider other)
        {
            // On ignore ce qui n'est pas un objet physique (mains, interacteurs...).
            if (other.attachedRigidbody == null) return;
            Verifier(other.attachedRigidbody.gameObject);
        }

        /// <summary>Vérifie l'objet présenté au lecteur.</summary>
        public void Verifier(GameObject objet)
        {
            var ticket = objet.GetComponentInParent<Ticket>();

            if (ticket != null && ticket.estValide && !ticket.dejaUtilise)
            {
                // ALORS : accès autorisé
                ticket.dejaUtilise = true;
                Afficher(Loc.T("ACCESS GRANTED\nHave a good flight, recruit!"), matVoyantOk);
                if (sonValidation != null) sonValidation.Jouer();
                if (barriere != null) barriere.Ouvrir();
                Destroy(ticket.gameObject, 1.5f); // le lecteur "avale" le ticket
                _retourAttente = -1f;
            }
            else
            {
                // SINON : refus
                NbRefus++;
                string raison = Loc.T(ticket == null ? "THIS IS NOT A TICKET" :
                                ticket.dejaUtilise ? "TICKET ALREADY USED" : "EXPIRED TICKET");
                Afficher(Loc.T("DENIED") + "\n" + raison, matVoyantErreur);
                if (sonErreur != null) sonErreur.Jouer();
                _retourAttente = Time.time + 2f;
            }
        }

        void Update()
        {
            if (_retourAttente > 0 && Time.time > _retourAttente && (barriere == null || !barriere.EstOuverte))
            {
                _retourAttente = -1f;
                Afficher(Loc.T("PLACE YOUR TICKET HERE"), matVoyantAttente);
            }
        }

        void Afficher(string texte, Material mat)
        {
            if (ecran != null) ecran.text = texte;
            if (voyant != null && mat != null) voyant.sharedMaterial = mat;
        }
    }
}
