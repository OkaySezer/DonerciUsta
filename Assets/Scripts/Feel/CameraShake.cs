using UnityEngine;

// Ekran sarsıntısı. Kamerayı kendisi oynatmaz, sadece "ne kadar kaydır" (Offset) der; CameraFollow bunu ekler.
// Böylece takip ile sarsıntı birbirine karışmaz.
public class CameraShake : MonoBehaviour
{
    [SerializeField] private float maxOffset = 0.35f; // en güçlü sarsıntıda kaç birim kayar
    [SerializeField] private float fadeSpeed = 2.2f;  // saniyede ne kadar söner
    [SerializeField] private float frequency = 22f;   // titreme hızı

    private float power; // 0 = sakin, 1 = en güçlü

    public Vector3 Offset { get; private set; }

    // strength: 0-1 arası.
    public void Shake(float strength)
    {
        power = Mathf.Clamp01(Mathf.Max(power, strength));
    }

    private void Update()
    {
        // unscaled: sarsıntı oyun bitip zaman durunca da düzgünce sönsün.
        power = Mathf.MoveTowards(power, 0f, fadeSpeed * Time.unscaledDeltaTime);

        // Perlin: zıplayan değil, akıcı bir rastgelelik (0-1 arası verir, -1..1'e çeviriyoruz).
        float time = Time.unscaledTime * frequency;
        float x = Mathf.PerlinNoise(time, 0f) * 2f - 1f;
        float y = Mathf.PerlinNoise(0f, time) * 2f - 1f;
        Offset = new Vector3(x, y, 0f) * (maxOffset * power * power); // karesi: sonu daha yumuşak söner
    }
}
