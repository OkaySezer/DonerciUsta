using UnityEngine;

// Sipariş balonunun üstündeki sabır çubuğu.
// Sadece gösterir: sabrın ne kadar kaldığına müşteri karar verir, bu script çubuğu ona göre boyar.
public class PatienceBar : MonoBehaviour
{
    [SerializeField] private SpriteRenderer fill; // dolan kısım (pivotu solda, sağdan kısalır)

    // Sabır → renk. "Fixed" modda keskin geçiş: 0–1/3 kırmızı, 1/3–2/3 sarı, 2/3–1 yeşil.
    // (Bahşiş de aynı üç bölgeye göre veriliyor.)
    [SerializeField] private Gradient colors = new Gradient
    {
        mode = GradientMode.Fixed,
        colorKeys = new[]
        {
            new GradientColorKey(new Color(0.90f, 0.25f, 0.20f), 0.333f), // kırmızı
            new GradientColorKey(new Color(0.98f, 0.78f, 0.20f), 0.666f), // sarı
            new GradientColorKey(new Color(0.35f, 0.80f, 0.30f), 1f),     // yeşil
        },
    };

    private float fullWidth; // çubuk doluyken genişliği

    private void Awake()
    {
        fullWidth = fill.size.x;
    }

    // value: 1 = sabır dolu, 0 = sabır bitti
    public void Set(float value)
    {
        value = Mathf.Clamp01(value);
        fill.size = new Vector2(fullWidth * value, fill.size.y); // kalan sabır kadar uzunluk
        fill.color = colors.Evaluate(value);                     // kalan sabra göre renk
    }
}
