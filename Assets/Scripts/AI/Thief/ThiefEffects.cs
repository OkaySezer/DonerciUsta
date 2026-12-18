using System.Collections;
using UnityEngine;

// Hırsızın dayak yerkenki GÖRÜNTÜSÜ: kızarma, saçılan yıldızlar, yere düşme.
// Ne zaman olacağına Thief karar verir, bu script sadece gösterir.
public class ThiefEffects : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private CharacterFacing facing;
    [SerializeField] private CharacterAnimator animator;
    [SerializeField] private ParticleSystem hitStars;     // vurunca saçılan yıldızlar
    [SerializeField] private GameObject dizzyStars;       // baygınken başında dönen yıldızlar
    [SerializeField] private int starsPerHit = 10;
    [SerializeField] private Color hitColor = new Color(1f, 0.35f, 0.3f);
    [SerializeField] private float flashTime = 0.2f;
    [SerializeField] private float fallTime = 0.35f;      // düşme animasyonu bitince yıldızlar çıkar

    private Coroutine flash;

    private void Awake() { dizzyStars.SetActive(false); }

    public void ShowHit()
    {
        hitStars.Emit(starsPerHit);
        if (flash != null) StopCoroutine(flash);
        flash = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        for (float time = 0f; time < flashTime; time += Time.deltaTime)
        {
            body.color = Color.Lerp(hitColor, Color.white, time / flashTime); // kırmızıdan normale dön
            yield return null;
        }
        body.color = Color.white;
    }

    public void ShowFaint() { StartCoroutine(Fall()); }

    private IEnumerator Fall()
    {
        facing.enabled = false; // savrulurken yön değiştirmesin
        animator.SetDown(true);
        yield return new WaitForSeconds(fallTime);

        // Sırtüstü düşer: sağa bakıyorsa başı solda kalır. Yıldızlar başının üstünde dönsün.
        Vector3 place = dizzyStars.transform.localPosition;
        bool headOnLeft = facing.Direction == Facing.Right || facing.Direction == Facing.Front;
        place.x = Mathf.Abs(place.x) * (headOnLeft ? -1f : 1f);
        dizzyStars.transform.localPosition = place;
        dizzyStars.SetActive(true);
    }

    public void ShowWakeUp()
    {
        dizzyStars.SetActive(false);
        animator.SetDown(false);
        facing.enabled = true;
    }
}
