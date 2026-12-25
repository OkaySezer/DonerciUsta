using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ekranın üstünde birkaç saniye görünen uyarı ("Hırsız kasada, koş!").
// ThiefSpawner ve CatSpawner'ın Announced olayını dinler. Kötü haber kırmızı, iyi haber yeşil.
public class AlertText : MonoBehaviour
{
    [SerializeField] private ThiefSpawner thieves;
    [SerializeField] private CatSpawner cats;
    [SerializeField] private Image panel;       // renkli kutu (açılıp kapanan kısım)
    [SerializeField] private TMP_Text label;
    [SerializeField] private float showTime = 3.5f;
    [SerializeField] private Color badColor = new Color(0.75f, 0.16f, 0.12f, 0.92f);
    [SerializeField] private Color goodColor = new Color(0.18f, 0.52f, 0.25f, 0.92f);

    private float timer;

    private void Awake()     { panel.gameObject.SetActive(false); }

    private void OnEnable()
    {
        thieves.Announced += Show;
        cats.Announced += Show;
    }

    private void OnDisable()
    {
        thieves.Announced -= Show;
        cats.Announced -= Show;
    }

    private void Show(string message, bool goodNews)
    {
        label.text = message;
        panel.color = goodNews ? goodColor : badColor;
        panel.gameObject.SetActive(true);
        timer = showTime;
    }

    private void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        if (timer <= 0f) panel.gameObject.SetActive(false);
    }
}
