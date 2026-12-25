using TMPro;
using UnityEngine;

// Karakterin yanında kısa süre görünen konuşma balonu ("Miyav!", "Pışt pışt!").
public class SpeechBubble : MonoBehaviour
{
    [SerializeField] private GameObject visuals; // balon + yazı (açılıp kapanan kısım)
    [SerializeField] private TMP_Text label;
    [SerializeField] private float showTime = 1.3f;

    private float timer;

    private void Awake() { Hide(); }

    public void Show(string text)
    {
        label.text = text;
        visuals.SetActive(true);
        timer = showTime;
    }

    public void Hide()
    {
        visuals.SetActive(false);
        timer = 0f;
    }

    private void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        if (timer <= 0f) Hide();
    }
}
