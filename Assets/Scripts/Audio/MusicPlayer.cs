using UnityEngine;

// Arka plan müziği: yumuşakça başlar, döner durur. İstenince kısılır.
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float normalVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float quietVolume = 0.1f;
    [SerializeField] private float fadeTime = 0.6f; // sesin sıfırdan tama çıkma süresi

    private AudioSource source;
    private bool quiet;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.volume = 0f;
    }

    public void SetQuiet(bool value) { quiet = value; }

    // Şu an olması gereken ses: oyuncunun ayarıyla çarpılır, müzik kapalıysa sıfırdır.
    private float Target
    {
        get
        {
            if (!GameSettings.MusicOn) return 0f;
            return (quiet ? quietVolume : normalVolume) * GameSettings.MusicVolume;
        }
    }

    private void Update()
    {
        // unscaled: duraklatınca oyun zamanı durur ama müzik yine de kısılabilsin
        source.volume = Mathf.MoveTowards(source.volume, Target, normalVolume / fadeTime * Time.unscaledDeltaTime);
    }
}
