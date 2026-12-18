using System.Collections;
using UnityEngine;

// Vurulunca geriye savrulma. Duvarın ya da masanın içine savurmaz: engele yaklaşınca önünde durur.
[RequireComponent(typeof(Rigidbody2D))]
public class Knockback : MonoBehaviour
{
    [SerializeField] private float distance = 1.3f; // ne kadar geri gider
    [SerializeField] private float duration = 0.15f;
    [SerializeField] private float wallGap = 0.5f;  // engelle arasında en az bu kadar boşluk kalsın

    private Rigidbody2D rb;

    public bool IsPushing { get; private set; }

    private void Awake() { rb = GetComponent<Rigidbody2D>(); }

    public void Push(Vector2 direction, AStarPathfinder map)
    {
        direction.Normalize();
        Vector2 target = rb.position + direction * FreeDistance(direction, map);
        target = map.NearestWalkable(target); // köşe dönerken vurulduysa boş kareye çek
        StartCoroutine(Slide(target - rb.position));
    }

    private IEnumerator Slide(Vector2 movement)
    {
        IsPushing = true;
        rb.linearVelocity = movement / duration;
        yield return new WaitForSeconds(duration);
        rb.linearVelocity = Vector2.zero;
        IsPushing = false;
    }

    // Küçük adımlarla ileri bak: ilk engelden önce ne kadar yer var?
    private float FreeDistance(Vector2 direction, AStarPathfinder map)
    {
        const float step = 0.1f;
        float free = 0f;
        while (free + step <= distance && map.IsWalkable(rb.position + direction * (free + step + wallGap))) free += step;
        return free;
    }
}
