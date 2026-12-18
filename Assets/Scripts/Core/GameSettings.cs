using UnityEngine;

// Oyuncunun ayarları. PlayerPrefs ile bilgisayara yazılır, oyun kapanınca da unutulmaz.
public static class GameSettings
{
    private const string VolumeKey = "ses";

    // Ana ses: 0 = sessiz, 1 = tam ses.
    public static float Volume
    {
        get => AudioListener.volume;
        set
        {
            AudioListener.volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        }
    }

    // Oyun açılırken kayıtlı sesi geri yükle.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
    }
}
