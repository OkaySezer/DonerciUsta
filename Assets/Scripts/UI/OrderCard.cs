using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sipariş şeridindeki tek bir kart (mutfaktaki sipariş fişi gibi):
// masa numarası + istenen yemeğin resmi + sabır çubuğu.
public class OrderCard : MonoBehaviour
{
    [SerializeField] private Image paper;         // kartın zemini
    [SerializeField] private TMP_Text tableLabel; // "Masa 4"
    [SerializeField] private Image[] slots;       // malzeme resimleri (üst üste konunca yemek olur)
    [SerializeField] private float iconScale = 0.58f;

    [Header("Sabır çubuğu")]
    [SerializeField] private RectTransform fill;  // dolan kısım
    [SerializeField] private Image fillImage;
    [SerializeField] private Gradient colors;     // sabır → renk (müşterinin başındaki çubukla aynı)

    [Header("Acele uyarısı")]
    [SerializeField, Range(0f, 1f)] private float urgentBelow = 1f / 3f; // sabır bunun altındaysa kart kızarır
    [SerializeField] private Color paperColor = new Color(1f, 0.97f, 0.89f);
    [SerializeField] private Color urgentColor = new Color(1f, 0.50f, 0.44f);
    [SerializeField] private float blinkSpeed = 6f;

    private Customer customer; // bu kart kimin siparişi?

    public void Show(Customer customer)
    {
        this.customer = customer;
        customer.PatienceChanged += OnPatienceChanged;
        tableLabel.text = "Masa " + customer.TableNumber;

        for (int i = 0; i < slots.Length; i++)
        {
            bool used = i < customer.Order.Ingredients.Count;
            slots[i].gameObject.SetActive(used);
            if (used) SetIcon(slots[i], customer.Order.Ingredients[i].Icon);
        }
        OnPatienceChanged(customer.Patience);
    }

    // Kart kaldırılınca müşteriyi dinlemeyi bırak.
    private void OnDestroy()
    {
        if (customer != null) customer.PatienceChanged -= OnPatienceChanged;
    }

    // Resmi kendi boyunda ve kendi tutma noktasından (pivot) yerleştir.
    // Böylece malzemeler müşterinin balonundaki gibi üst üste tam oturur.
    private void SetIcon(Image image, Sprite icon)
    {
        image.sprite = icon;
        image.rectTransform.pivot = icon.pivot / icon.rect.size;
        image.rectTransform.sizeDelta = icon.rect.size * iconScale;
        image.rectTransform.anchoredPosition = Vector2.zero;
    }

    // Kart müşteriye sormaz, müşteri "sabrım değişti" diye haber verir.
    private void OnPatienceChanged(float patience)
    {
        fill.anchorMax = new Vector2(patience, 1f); // sağ kenarı sabır kadar ileride dursun
        fillImage.color = colors.Evaluate(patience);

        // Sabrı azaldıysa kart kırmızıya gidip gelir: "önce buna koş!"
        float blink = patience < urgentBelow ? Mathf.PingPong(Time.time * blinkSpeed / Mathf.PI, 1f) * 0.5f + 0.5f : 0f;
        paper.color = Color.Lerp(paperColor, urgentColor, blink);
    }
}
