using UnityEngine;

// Baygın hırsızın başında yatık bir çember çizerek dönen yıldızlar.
public class DizzyStars : MonoBehaviour
{
    [SerializeField] private Transform[] stars;
    [SerializeField] private float width = 0.45f;   // çemberin yarı genişliği
    [SerializeField] private float height = 0.14f;  // yandan bakıldığı için basık
    [SerializeField] private float turnsPerSecond = 0.8f;

    private void Update()
    {
        for (int i = 0; i < stars.Length; i++)
        {
            float angle = (Time.time * turnsPerSecond + (float)i / stars.Length) * 2f * Mathf.PI; // eşit aralıklı
            stars[i].localPosition = new Vector3(Mathf.Cos(angle) * width, Mathf.Sin(angle) * height, 0f);
        }
    }
}
