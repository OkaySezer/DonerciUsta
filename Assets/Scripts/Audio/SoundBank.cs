using System;
using UnityEngine;

// "Ses bankası": hangi olayda hangi ses dosyası, ne kadar yüksek çalacak?
// Sesi değiştirmek için kod değil, bu dosya değişir.
[CreateAssetMenu(menuName = "DonerciUsta/Sound Bank")]
public class SoundBank : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public GameSound sound;
        public AudioClip[] clips;                       // birden fazlaysa her seferinde rastgele biri çalar
        [Range(0f, 1f)] public float volume = 0.7f;
        [Range(0f, 0.3f)] public float pitchChange;     // her çalışta biraz ince/kalın olsun, robot gibi tekrarlamasın
    }

    [SerializeField] private Entry[] entries;

    public Entry Find(GameSound sound)
    {
        foreach (Entry entry in entries)
            if (entry.sound == sound) return entry;
        return null;
    }
}
