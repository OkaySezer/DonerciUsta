using TMPro;
using UnityEngine;

// Ekrandaki para yazısı.
// Kasayı her karede kontrol ETMEZ: kasa "para değişti" dediğinde (Changed olayı) yazıyı günceller.
// Bir TextMeshPro yazısının üstüne eklenir.
public class MoneyText : MonoBehaviour
{
    [SerializeField] private Wallet wallet;   // hangi kasayı gösteriyoruz
    [SerializeField] private GameStateManager game; // günün hedefini buradan okur (boşsa sadece para yazılır)

    [SerializeField] private float minPanelWidth = 340f; // koyu kutu en az bu kadar geniş olsun

    private TMP_Text label;
    private RectTransform panel; // yazının arkasındaki koyu kutu

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        label.textWrappingMode = TextWrappingModes.NoWrap; // sayı büyüse de alt satıra inmesin
        panel = (RectTransform)transform.parent;
    }

    private void OnEnable()
    {
        wallet.Changed += Show; // kasayı dinlemeye başla
        Show(wallet.Money);     // ilk değeri hemen yaz (oyun başında 0)
    }

    private void OnDisable()
    {
        wallet.Changed -= Show; // dinlemeyi bırak
    }

    private void Show(int money)
    {
        // Para birimini yanındaki coin gösteriyor. Hedef varsa "340 / 500" gibi yaz.
        label.text = game == null ? money.ToString() : $"{money} <size=70%>/ {game.Day.MoneyGoal}</size>";

        // Kutuyu yazıya göre genişlet. (sizeDelta.x eksi bir sayı: coin ve kenarlar için bırakılan boşluk.)
        float needed = label.preferredWidth - label.rectTransform.sizeDelta.x;
        panel.sizeDelta = new Vector2(Mathf.Max(minPanelWidth, needed), panel.sizeDelta.y);
    }
}
