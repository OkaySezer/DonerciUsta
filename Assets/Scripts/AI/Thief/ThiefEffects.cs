using System.Collections;
using UnityEngine;

// Hırsızın dayak yerkenki GÖRÜNTÜSÜ: kızarma, saçılan yıldızlar, yere düşme.
// Ne zaman olacağına Thief karar verir, bu script sadece gösterir.
public class ThiefEffects : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private CharacterFacing facing;
    [SerializeField] private ParticleSystem hitStars;     // vurunca saçılan yıldızlar
    [SerializeField] private GameObject dizzyStars;       // baygınken başında dönen yıldızlar
    [SerializeField] private Sprite fallingSprite;
    [SerializeField] private Sprite lyingSprite;
    [SerializeField] private int starsPerHit = 10;
    [SerializeField] private Color hitColor = new Color(1f, 0.35f, 0.3f);
    [SerializeField] private float flashTime = 0.2f;
    [SerializeField] private float fallTime = 0.12f;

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
        facing.enabled = false; // yoksa savrulurken yön resmini geri koyar
        body.sprite = fallingSprite;
        yield return new WaitForSeconds(fallTime);
        body.sprite = lyingSprite;
        dizzyStars.SetActive(true);
    }

    public void ShowWakeUp()
    {
        dizzyStars.SetActive(false);
        body.sprite = facing.Look.front;
        facing.enabled = true;
    }
}
