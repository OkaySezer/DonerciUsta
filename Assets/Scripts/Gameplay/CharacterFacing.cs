using UnityEngine;

// Karakteri (usta ya da müşteri) gittiği yöne döndürür: yönüne göre doğru resmi gösterir.
// Resimleri "görünüş kartından" (CharacterLook) alır.
public class CharacterFacing : MonoBehaviour
{
    [SerializeField] private CharacterLook look; // bu karakterin görünüş kartı

    private SpriteRenderer sr;  // resmi gösteren parça
    private Rigidbody2D rb;     // gövde

    public CharacterLook Look => look;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (look != null) sr.sprite = look.front; // başlangıçta öne baksın
    }

    // Kartı oyun sırasında değiştir (spawner her müşteriye rastgele kart verecek).
    public void SetLook(CharacterLook newLook)
    {
        look = newLook;
        sr.sprite = look.front;
    }

    private void Update()
    {
        Vector2 v = rb.linearVelocity;       // ne tarafa gidiyor?

        if (v.magnitude < 0.1f) return;      // duruyorsa resmi değiştirme

        if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) // yana mı gidiyor?
            sr.sprite = v.x > 0 ? look.right : look.left;
        else                                 // yukarı ya da aşağı mı?
            sr.sprite = v.y > 0 ? look.back : look.front;
    }
}
