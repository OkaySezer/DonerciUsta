using UnityEngine;
using UnityEngine.UI;

// Ekranın sol altındaki stamina göstergesi: her dolu kutu bir atılma hakkı.
// Stamina yokken atılmaya çalışılırsa kutular kısa süre kırmızı yanar.
public class StaminaBar : MonoBehaviour
{
    [SerializeField] private PlayerDash dash;
    [SerializeField] private Image[] fills;               // kutuların dolan kısmı, soldan sağa
    [SerializeField] private Color readyColor = new Color(1f, 0.8f, 0.25f);        // dolu kutu
    [SerializeField] private Color refillingColor = new Color(0.75f, 0.65f, 0.5f); // dolmakta olan kutu
    [SerializeField] private Color emptyColor = new Color(0.95f, 0.25f, 0.2f);     // uyarı
    [SerializeField] private float warningTime = 0.35f;

    private float warningTimer;

    private void OnEnable()  { dash.Exhausted += OnExhausted; }
    private void OnDisable() { dash.Exhausted -= OnExhausted; }

    private void OnExhausted() { warningTimer = warningTime; }

    private void Update()
    {
        warningTimer -= Time.deltaTime;
        bool warning = warningTimer > 0f;

        for (int i = 0; i < fills.Length; i++)
        {
            // Stamina 1.4 ise: 1. kutu tam, 2. kutu 0.4 dolu, 3. kutu boş.
            float amount = Mathf.Clamp01(dash.Stamina - i);
            fills[i].fillAmount = warning ? 1f : amount; // uyarıda bütün kutular kırmızı görünsün
            fills[i].color = warning ? emptyColor : amount >= 1f ? readyColor : refillingColor;
        }
    }
}
