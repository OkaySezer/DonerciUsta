using System.Collections;
using UnityEngine;

// Önemli bir anda (hırsızı yakalama gibi) oyunu göz kırpması kadar yavaşlatır, vuruş hissi verir.
public class HitStop : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField, Range(0.01f, 1f)] private float slowScale = 0.05f; // yavaşlarken zamanın hızı

    private Coroutine running;

    public void Play(float seconds)
    {
        if (!game.IsRunning) return;
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Freeze(seconds));
    }

    private IEnumerator Freeze(float seconds)
    {
        Time.timeScale = slowScale;
        yield return new WaitForSecondsRealtime(seconds);
        if (game.IsRunning) Time.timeScale = 1f; // bu arada oyun duraklatıldıysa ya da bittiyse dokunma
        running = null;
    }
}
