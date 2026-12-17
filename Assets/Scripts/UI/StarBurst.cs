using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Arayüzde yıldız patlaması: Play denen yerden etrafa yıldızlar saçılır, düşerken küçülüp kaybolur.
public class StarBurst : MonoBehaviour
{
    [SerializeField] private Sprite star;
    [SerializeField] private Color color = new Color(1f, 0.76f, 0.15f);
    [SerializeField] private int count = 18;
    [SerializeField] private float speed = 800f;     // saçılma hızı (piksel/saniye)
    [SerializeField] private float gravity = 900f;   // aşağı çekilme
    [SerializeField] private float lifeTime = 0.9f;
    [SerializeField] private float size = 62f;

    public void Play(Vector3 worldPosition)
    {
        for (int i = 0; i < count; i++) StartCoroutine(Fly(worldPosition, 360f * i / count));
    }

    private IEnumerator Fly(Vector3 worldPosition, float angle)
    {
        Image image = new GameObject("Yildiz", typeof(RectTransform)).AddComponent<Image>();
        image.sprite = star;
        image.color = color;
        image.raycastTarget = false;
        RectTransform rt = image.rectTransform;
        rt.SetParent(transform, false);
        rt.position = worldPosition;
        rt.sizeDelta = Vector2.one * (size * Random.Range(0.6f, 1.2f));

        Vector2 start = rt.anchoredPosition;
        Vector2 velocity = Quaternion.Euler(0f, 0f, angle + Random.Range(-10f, 10f)) * Vector2.up * (speed * Random.Range(0.5f, 1f));
        float spin = Random.Range(-360f, 360f);

        yield return UiAnim.Run(lifeTime, t =>
        {
            float time = t * lifeTime;
            rt.anchoredPosition = start + velocity * time + Vector2.down * (0.5f * gravity * time * time);
            rt.localRotation = Quaternion.Euler(0f, 0f, spin * time);
            rt.localScale = Vector3.one * (1f - t * t);
        });
        Destroy(rt.gameObject);
    }
}
