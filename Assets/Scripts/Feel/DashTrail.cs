using System.Collections;
using UnityEngine;

// Atılırken ustanın arkasında kalan soluk kopyalar. Kopyalar oyun başında bir kez yapılır, hep aynıları kullanılır.
public class DashTrail : MonoBehaviour
{
    [SerializeField] private PlayerDash dash;
    [SerializeField] private SpriteRenderer source;  // kopyalanacak resim (usta)
    [SerializeField] private int ghostCount = 5;
    [SerializeField] private float fadeTime = 0.3f;
    [SerializeField] private Color ghostColor = new Color(1f, 0.85f, 0.5f, 0.6f);

    private SpriteRenderer[] ghosts;

    private void Awake()
    {
        ghosts = new SpriteRenderer[ghostCount];
        for (int i = 0; i < ghostCount; i++)
        {
            ghosts[i] = new GameObject("Iz").AddComponent<SpriteRenderer>();
            ghosts[i].sharedMaterial = source.sharedMaterial;
            ghosts[i].spriteSortPoint = source.spriteSortPoint;
            ghosts[i].enabled = false;
        }
    }

    private void OnEnable()  { dash.Dashed += OnDashed; }
    private void OnDisable() { dash.Dashed -= OnDashed; }

    private void OnDashed() { StartCoroutine(LeaveGhosts()); }

    // Atılma boyunca eşit aralıklarla birer kopya bırak.
    private IEnumerator LeaveGhosts()
    {
        foreach (SpriteRenderer ghost in ghosts)
        {
            StartCoroutine(Fade(ghost));
            yield return new WaitForSeconds(dash.Duration / ghostCount);
        }
    }

    private IEnumerator Fade(SpriteRenderer ghost)
    {
        ghost.transform.position = source.transform.position;
        ghost.sprite = source.sprite;
        ghost.enabled = true;
        for (float time = 0f; time < fadeTime; time += Time.deltaTime)
        {
            Color color = ghostColor;
            color.a *= 1f - time / fadeTime;
            ghost.color = color;
            yield return null;
        }
        ghost.enabled = false;
    }
}
