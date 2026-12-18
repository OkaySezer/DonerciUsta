using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ses ayarı çubuğu. Ana menüde de duraklatma ekranında da aynı script kullanılır.
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text percentLabel; // "%80"

    private void Awake()
    {
        slider.onValueChanged.AddListener(OnSliderMoved);
    }

    private void OnEnable()
    {
        slider.SetValueWithoutNotify(GameSettings.Volume); // açılınca şu anki sesi göster
        ShowPercent();
    }

    private void OnSliderMoved(float value)
    {
        GameSettings.Volume = value;
        ShowPercent();
    }

    private void ShowPercent()
    {
        percentLabel.text = "%" + Mathf.RoundToInt(GameSettings.Volume * 100f);
    }
}
