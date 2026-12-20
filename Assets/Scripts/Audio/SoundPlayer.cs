using System.Collections.Generic;
using UnityEngine;

// Hoparlör: adı söylenen sesi bankadan bulup çalar. Ne zaman çalınacağına başkaları karar verir.
public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private SoundBank bank;
    [SerializeField, Min(1)] private int voiceCount = 8; // aynı anda en fazla kaç ses

    private AudioSource[] voices; // oyun başında bir kez yapılır, sırayla hep aynıları kullanılır
    private int nextVoice;
    private readonly Dictionary<GameSound, AudioSource> loops = new Dictionary<GameSound, AudioSource>();

    private void Awake()
    {
        voices = new AudioSource[voiceCount];
        for (int i = 0; i < voiceCount; i++) voices[i] = NewVoice();
    }

    private AudioSource NewVoice()
    {
        AudioSource voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        return voice;
    }

    public void Play(GameSound sound)
    {
        if (!Prepare(voices[nextVoice], sound)) return;
        voices[nextVoice].Play();
        nextVoice = (nextVoice + 1) % voices.Length;
    }

    // Döngü sesini (döner kesme, alarm) başlat ya da sustur.
    public void SetLoop(GameSound sound, bool on)
    {
        if (!loops.TryGetValue(sound, out AudioSource voice))
        {
            if (!on) return;
            voice = NewVoice();
            voice.loop = true;
            loops.Add(sound, voice);
        }

        if (!on) voice.Stop();
        else if (!voice.isPlaying && Prepare(voice, sound)) voice.Play();
    }

    // Oyun duraklayınca döngüler de beklesin.
    public void PauseLoops(bool paused)
    {
        foreach (KeyValuePair<GameSound, AudioSource> loop in loops)
        {
            if (paused) loop.Value.Pause();
            else
            {
                loop.Value.volume = bank.Find(loop.Key).volume * GameSettings.EffectsVolume; // dururken ayar değişmiş olabilir
                loop.Value.UnPause();
            }
        }
    }

    private bool Prepare(AudioSource voice, GameSound sound)
    {
        SoundBank.Entry entry = bank.Find(sound);
        if (entry == null || entry.clips.Length == 0) return false;

        voice.clip = entry.clips[Random.Range(0, entry.clips.Length)];
        voice.volume = entry.volume * GameSettings.EffectsVolume;
        voice.pitch = 1f + Random.Range(-entry.pitchChange, entry.pitchChange);
        return true;
    }
}
