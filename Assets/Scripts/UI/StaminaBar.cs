using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Ekranın sol altındaki stamina göstergesi: her dolu kutu bir atılma hakkı.
// Staminaya her karede bakmaz: PlayerDash "değişti" diye haber verince yenilenir.
// Stamina yokken atılmaya çalışılırsa kutular kısa süre kırmızı yanar.
public class StaminaBar : MonoBehaviour
{
    [SerializeField] private PlayerDash dash;
    [SerializeField] private Image[] fills;               // kutuların dolan kısmı, soldan sağa
    [SerializeField] private Color readyColor = new Color(1f, 0.8f, 0.25f);        // dolu kutu
    [SerializeField] private Color refillingColor = new Color(0.75f, 0.65f, 0.5f); // dolmakta olan kutu
    [SerializeField] private Color emptyColor = new Color(0.95f, 0.25f, 0.2f);     // uyarı
    [SerializeField] private float warningTime = 0.35f;

    private bool warning; // şu an kırmızı uyarı mı gösteriliyor?

    private void OnEnable()
    {
        dash.StaminaChanged += OnStaminaChanged;
        dash.Exhausted += OnExhausted;
    }

    private void OnDisable()
    {
        dash.StaminaChanged -= OnStaminaChanged;
        dash.Exhausted -= OnExhausted;
        warning = false;
    }

    private void Start() { Show(dash.Stamina); } // ilk görüntü; sonrası olaylarla değişir

    private void OnStaminaChanged(float stamina)
    {
        if (!warning) Show(stamina); // uyarı bitince zaten yeniden çizilecek
    }

    private void OnExhausted()
    {
        StopAllCoroutines(); // üst üste basılırsa uyarı süresi baştan başlasın
        StartCoroutine(Warn());
    }

    // Bütün kutuları kısa süre kırmızı yak, sonra gerçek staminayı göster.
    private IEnumerator Warn()
    {
        warning = true;
        foreach (Image fill in fills)
        {
            fill.fillAmount = 1f;
            fill.color = emptyColor;
        }
        yield return new WaitForSeconds(warningTime);
        warning = false;
        Show(dash.Stamina);
    }

    private void Show(float stamina)
    {
        for (int i = 0; i < fills.Length; i++)
        {
            // Stamina 1.4 ise: 1. kutu tam, 2. kutu 0.4 dolu, 3. kutu boş.
            float amount = Mathf.Clamp01(stamina - i);
            fills[i].fillAmount = amount;
            fills[i].color = amount >= 1f ? readyColor : refillingColor;
        }
    }
}
