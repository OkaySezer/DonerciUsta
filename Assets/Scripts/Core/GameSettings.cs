using UnityEngine;

// Oyuncunun ses ayarları. PlayerPrefs ile bilgisayara yazılır, oyun kapanınca da unutulmaz.
// Müzik ve efektler ayrı ayrı kısılır: 0 = sessiz, 1 = tam ses.
public static class GameSettings
{
    private const string MusicKey = "muzikSesi";
    private const string EffectsKey = "efektSesi";
    private const string MusicOnKey = "muzikAcik";
    private const float DefaultVolume = 0.8f;

    private static float musicVolume = DefaultVolume;
    private static float effectsVolume = DefaultVolume;
    private static bool musicOn = true;

    public static float MusicVolume
    {
        get => musicVolume;
        set
        {
            musicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicKey, musicVolume);
        }
    }

    public static float EffectsVolume
    {
        get => effectsVolume;
        set
        {
            effectsVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(EffectsKey, effectsVolume);
        }
    }

    // Müzik tamamen kapatılabilir. Çubuğun yeri unutulmaz, açınca eski sesine döner.
    public static bool MusicOn
    {
        get => musicOn;
        set
        {
            musicOn = value;
            PlayerPrefs.SetInt(MusicOnKey, value ? 1 : 0);
        }
    }

    // Oyun açılırken kayıtlı ayarları geri yükle.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        AudioListener.volume = 1f; // ana ses hep açık, kısma işini iki çubuk yapar
        musicVolume = PlayerPrefs.GetFloat(MusicKey, DefaultVolume);
        effectsVolume = PlayerPrefs.GetFloat(EffectsKey, DefaultVolume);
        musicOn = PlayerPrefs.GetInt(MusicOnKey, 1) == 1;
    }
}
