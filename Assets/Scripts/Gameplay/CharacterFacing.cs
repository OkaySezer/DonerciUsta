using UnityEngine;

// Karakteri (usta ya da müşteri) gittiği yöne döndürür: yönüne göre doğru resmi gösterir.
public class CharacterFacing : MonoBehaviour
{
    [SerializeField] private Sprite front;  // ön
    [SerializeField] private Sprite back;   // arka
    [SerializeField] private Sprite right;  // sağ
    [SerializeField] private Sprite left;   // sol

    private SpriteRenderer sr;  // resmi gösteren parça
    private Rigidbody2D rb;     // gövde

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Vector2 v = rb.linearVelocity;       // ne tarafa gidiyor?

        if (v.magnitude < 0.1f) return;      // duruyorsa resmi değiştirme

        if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) // yana mı gidiyor?
            sr.sprite = v.x > 0 ? right : left;
        else                                 // yukarı ya da aşağı mı?
            sr.sprite = v.y > 0 ? back : front;
    }
}
