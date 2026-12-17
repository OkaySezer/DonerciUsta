using System.Collections.Generic;
using UnityEngine;

// NPC'nin gözleri: "Şu nesneyi görebiliyor muyum?"
// Görmek için iki şart var:
//   1) Menzil: nesne yeterince yakın olmalı.
//   2) Görüş hattı: gözden nesneye çekilen çizgide (Raycast2D) arada duvar, tezgah gibi bir engel olmamalı.
public class Perception2D : MonoBehaviour
{
    [SerializeField] private float range = 5f;                        // ne kadar uzağı görür
    [SerializeField] private Vector2 eyeOffset = new Vector2(0f, 0.6f); // gözün ayağa göre yüksekliği

    // Son bakılan şeyler (sadece Scene penceresinde çizgi çizmek için)
    private readonly Dictionary<Collider2D, bool> lastChecks = new Dictionary<Collider2D, bool>();

    public float Range => range;
    public void SetRange(float newRange) { range = newRange; } // güçlendirme görüşü uzatabilir
    private Vector2 Eye => (Vector2)transform.position + eyeOffset;

    public bool CanSee(Collider2D target)
    {
        bool seen = InRange(target) && HasLineOfSight(target);
        lastChecks[target] = seen;
        return seen;
    }

    private bool InRange(Collider2D target)
    {
        return Vector2.Distance(Eye, target.bounds.center) <= range;
    }

    // Gözden hedefin ortasına bir çizgi çek, çizginin değdiği şeylere yakından uzağa bak.
    private bool HasLineOfSight(Collider2D target)
    {
        foreach (RaycastHit2D hit in Physics2D.LinecastAll(Eye, target.bounds.center))
        {
            if (hit.collider == target) return true; // önce hedefe değdi: görüyor

            // Tetikleyiciler (görünmez alanlar) ve hareket edenler (usta, müşteriler) görüşü kapatmaz.
            if (hit.collider.isTrigger || hit.rigidbody != null) continue;

            return false; // önce bir engele değdi: göremiyor
        }
        return true;
    }

    // Scene penceresinde: görme menzili (sarı daire), son bakılanlar (yeşil = görüyor, kırmızı = engel ya da uzak).
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Eye, range);

        foreach (KeyValuePair<Collider2D, bool> check in lastChecks)
        {
            if (check.Key == null) continue;
            Gizmos.color = check.Value ? Color.green : Color.red;
            Gizmos.DrawLine(Eye, check.Key.bounds.center);
        }
    }
}
