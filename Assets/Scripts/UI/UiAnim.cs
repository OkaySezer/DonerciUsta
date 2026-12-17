using System;
using System.Collections;
using UnityEngine;

// Küçük arayüz animasyonları için yardımcı.
// Run, verilen süre boyunca her karede "ne kadarı bitti" (0 → 1) diye haber verir; ne yapılacağına çağıran karar verir.
// Gün sonunda oyun zamanı durduğu (timeScale = 0) için gerçek zamanı (unscaled) kullanır.
public static class UiAnim
{
    public static IEnumerator Run(float duration, Action<float> step)
    {
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            step(time / duration);
            yield return null;
        }
        step(1f); // son hali tam otursun
    }

    // Hızlı başlar, yavaşlayarak durur.
    public static float EaseOut(float t) { return 1f - (1f - t) * (1f - t); }

    // Hedefi biraz geçip geri gelir: "hop" diye zıplama hissi verir.
    public static float Bounce(float t)
    {
        const float overshoot = 1.7f;
        float u = t - 1f;
        return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
    }
}
