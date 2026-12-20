using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ses ayarı çubuğu. Müzik ve efektler için birer tane var; ana menü de duraklatma ekranı da bunu kullanır.
public class VolumeSlider : MonoBehaviour
{
    private enum Channel { Music, Effects }

    [SerializeField] private Channel channel;       // bu çubuk neyi kısıyor?
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text percentLabel; // "%80"

    [Header("Çubuk oynarken örnek ses (sadece efektlerde, boş olabilir)")]
    [SerializeField] private SoundPlayer preview;
    [SerializeField] private float previewInterval = 0.12f;

    private float nextPreview;

    private float Volume
    {
        get => channel == Channel.Music ? GameSettings.MusicVolume : GameSettings.EffectsVolume;
        set
        {
            if (channel == Channel.Music) GameSettings.MusicVolume = value;
            else GameSettings.EffectsVolume = value;
        }
    }

    private void Awake()
    {
        slider.onValueChanged.AddListener(OnSliderMoved);
    }

    private void OnEnable()
    {
        slider.SetValueWithoutNotify(Volume); // açılınca şu anki sesi göster
        ShowPercent();
    }

    private void OnSliderMoved(float value)
    {
        Volume = value;
        ShowPercent();

        if (preview == null || Time.unscaledTime < nextPreview) return;
        nextPreview = Time.unscaledTime + previewInterval;
        preview.Play(GameSound.Click); // ne kadar yüksek olduğunu duysun
    }

    private void ShowPercent()
    {
        percentLabel.text = "%" + Mathf.RoundToInt(Volume * 100f);
    }
}
