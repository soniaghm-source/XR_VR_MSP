using UnityEngine;

namespace Skyforge
{
    /// <summary>Distributeur : appuyer sur le bouton fait apparaître un ticket valide.</summary>
    public class TicketDispenser : MonoBehaviour
    {
        public GameObject prefabTicket;
        public Transform pointDeSortie;
        public SpatialSound sonImpression;
        public int maxTicketsPresents = 3;

        public Ticket DernierTicket { get; private set; }
        readonly System.Collections.Generic.List<GameObject> _tickets = new System.Collections.Generic.List<GameObject>();

        public void DistribuerTicket()
        {
            _tickets.RemoveAll(t => t == null);
            if (_tickets.Count >= maxTicketsPresents)
            {
                // Si trop de tickets traînent : on supprime le plus ancien.
                Destroy(_tickets[0]);
                _tickets.RemoveAt(0);
            }
            var go = Instantiate(prefabTicket, pointDeSortie.position, pointDeSortie.rotation);
            go.name = "Ticket_Embarquement";
            _tickets.Add(go);
            DernierTicket = go.GetComponent<Ticket>();
            if (sonImpression != null) sonImpression.Jouer();
        }
    }
}
