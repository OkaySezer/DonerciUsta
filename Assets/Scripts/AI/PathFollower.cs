using System;
using System.Collections.Generic;
using UnityEngine;

// Kendisine verilen yol listesini (A*'tan gelen noktalar) sırayla takip eder.
// Yolu kendisi bulmaz, sadece yürür: "navigasyon söyler, şoför sürer".
[RequireComponent(typeof(Rigidbody2D))]
public class PathFollower : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f; // yürüme hızı (ustadan biraz yavaş)

    private Rigidbody2D rb;
    private List<Vector3> path; // takip edilen noktalar
    private int index;          // şu an hangi noktaya gidiyoruz

    public float Speed => speed;
    public bool IsMoving => path != null;

    // Yolun sonuna varınca haber verir (ileride müşteri "vardım, oturayım" diyecek).
    public event Action Arrived;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Yürüme hızını değiştir (hırsız kaçarken hızlanır).
    public void SetSpeed(float newSpeed) { speed = newSpeed; }

    // Yeni bir yol ver ve yürümeye başla.
    public void Follow(List<Vector3> newPath)
    {
        if (newPath == null || newPath.Count == 0)
        {
            Stop();
            return;
        }
        path = newPath;
        index = 0;
    }

    // Yürümeyi bırak, olduğun yerde dur.
    public void Stop()
    {
        path = null;
        rb.linearVelocity = Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (path == null) return;

        Vector2 target = path[index];
        Vector2 toTarget = target - rb.position;   // hedef noktaya ok
        float step = speed * Time.fixedDeltaTime;  // bu fizik adımında gidebileceğimiz yol

        if (toTarget.magnitude <= step)
        {
            index++;

            if (index >= path.Count)
            {
                // Son nokta: tam üstüne koy ve DUR. (Hızı sıfırlamazsak kaymaya devam eder.)
                rb.position = target;
                Stop();
                Arrived?.Invoke();
                return;
            }

            // Ara nokta: bu adımda tam üstüne gelecek kadar hızlan, sonra sıradakini hedefle.
            rb.linearVelocity = toTarget / Time.fixedDeltaTime;
            return;
        }

        rb.linearVelocity = toTarget.normalized * speed; // hedefe doğru sabit hızla yürü
    }

    // Kalan yolu Scene'de sarı çizgiyle göster.
    private void OnDrawGizmos()
    {
        if (path == null) return;
        Gizmos.color = Color.yellow;
        Vector3 from = transform.position;
        for (int i = index; i < path.Count; i++)
        {
            Gizmos.DrawLine(from, path[i]);
            from = path[i];
        }
    }
}
