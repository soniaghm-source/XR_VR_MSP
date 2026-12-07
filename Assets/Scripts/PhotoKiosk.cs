using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Quiosque de fotos: mostra 6 fotos numeradas (2081, 2082, ...) no ecra grande,
// a pessoa escreve o numero no tablet e a foto escolhida sai impressa pela ranhura.
public class PhotoKiosk : MonoBehaviour
{
    [Header("Fotos (pela ordem: 2081, 2082, ...)")]
    public Sprite[] photos;
    public int startNumber = 2081;

    [Header("Ecra grande")]
    public Image[] screenImages;
    public TMP_Text[] screenLabels;

    [Header("Tablet")]
    public TMP_Text display;
    public int maxDigits = 4;

    [Header("Impressao")]
    public Transform printSpawn;
    public Material printMaterial;
    public Vector2 printSize = new Vector2(0.2f, 0.12f);
    public float slideDistance = 0.18f;
    public float printDuration = 1.5f;

    const string Prompt = "Enter photo number";
    string input = "";
    bool printing;

    void Start()
    {
        for (int i = 0; i < screenImages.Length; i++)
        {
            bool has = photos != null && i < photos.Length && photos[i] != null;
            screenImages[i].sprite = has ? photos[i] : null;
            screenImages[i].color = has ? Color.white : new Color(1, 1, 1, 0.15f);
            if (screenLabels != null && i < screenLabels.Length)
                screenLabels[i].text = (startNumber + i).ToString();
        }
        display.text = Prompt;
    }

    public void PressDigit(int digit)
    {
        if (printing || input.Length >= maxDigits) return;
        input += digit;
        display.text = input;
    }

    public void PressClear()
    {
        if (printing) return;
        input = "";
        display.text = Prompt;
    }

    public void PressOK()
    {
        if (printing) return;
        if (!int.TryParse(input, out int code))
        {
            display.text = "Type a number first";
            return;
        }
        int index = code - startNumber;
        if (photos == null || index < 0 || index >= photos.Length || photos[index] == null)
        {
            display.text = $"Photo {code} not found";
            input = "";
            return;
        }
        StartCoroutine(Print(photos[index], code));
    }

    IEnumerator Print(Sprite photo, int code)
    {
        printing = true;
        display.text = $"Printing {code}...";

        // a foto impressa: um quad com a imagem, deitado, que desliza para fora da ranhura
        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = $"PrintedPhoto_{code}";
        Destroy(go.GetComponent<Collider>());
        var box = go.AddComponent<BoxCollider>();
        box.size = new Vector3(1f, 1f, 0.02f);

        var mat = new Material(printMaterial);
        mat.mainTexture = photo.texture;
        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", photo.texture);
        go.GetComponent<Renderer>().material = mat;

        go.transform.localScale = new Vector3(printSize.x, printSize.y, 1f);
        Quaternion rot = printSpawn.rotation * Quaternion.Euler(90f, 0f, 0f);
        Vector3 start = printSpawn.position;
        Vector3 end = start - printSpawn.forward * slideDistance;
        go.transform.SetPositionAndRotation(start, rot);

        float t = 0f;
        while (t < printDuration)
        {
            t += Time.deltaTime;
            go.transform.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t / printDuration));
            yield return null;
        }

        input = "";
        display.text = "Enjoy your photo!";
        printing = false;

        yield return new WaitForSeconds(2f);
        if (!printing && input == "") display.text = Prompt;
    }
}
