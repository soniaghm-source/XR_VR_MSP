using UnityEngine;
using TMPro;

// Controla o ecra da maquina de bilhetes: numero de pessoas e botao de comprar.
public class TicketMachineUI : MonoBehaviour
{
    public TMP_Text peopleText;
    public int minPeople = 1;
    public int maxPeople = 10;

    [Header("Opcional: bilhete que aparece na ranhura ao comprar")]
    public GameObject ticketPrefab;
    public Transform ticketSpawnPoint;

    private int people = 1;

    void Start()
    {
        people = Mathf.Clamp(people, minPeople, maxPeople);
        UpdateText();
    }

    public void AddPerson()
    {
        if (people < maxPeople) people++;
        UpdateText();
    }

    public void RemovePerson()
    {
        if (people > minPeople) people--;
        UpdateText();
    }

    public void Buy()
    {
        Debug.Log($"Bought {people} ticket(s)");
        if (ticketPrefab != null && ticketSpawnPoint != null)
        {
            for (int i = 0; i < people; i++)
            {
                Vector3 offset = ticketSpawnPoint.forward * 0.02f * i;
                Instantiate(ticketPrefab, ticketSpawnPoint.position + offset, ticketSpawnPoint.rotation);
            }
        }
    }

    void UpdateText()
    {
        if (peopleText != null) peopleText.text = $"People: {people}";
    }
}
