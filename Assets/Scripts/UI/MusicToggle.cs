using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Müziği tamamen açıp kapatan düğme. Efektler etkilenmez.
public class MusicToggle : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color onColor = new Color(0.20f, 0.62f, 0.47f);
    [SerializeField] private Color offColor = new Color(0.72f, 0.66f, 0.58f);

    private void Awake() { button.onClick.AddListener(Toggle); }

    private void OnEnable() { Show(); } // açılınca şu anki ayarı göster

    private void Toggle()
    {
        GameSettings.MusicOn = !GameSettings.MusicOn;
        Show();
    }

    private void Show()
    {
        label.text = GameSettings.MusicOn ? "Açık" : "Kapalı";
        background.color = GameSettings.MusicOn ? onColor : offColor;
    }
}
