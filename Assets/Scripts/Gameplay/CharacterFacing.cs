using UnityEngine;

public enum Facing { Front, Back, Right, Left }

// Karakterin hangi yöne baktığını tutar: yürürken gittiği yöne döner, durunca son yönünde kalır.
// Resmi kendisi değiştirmez, onu CharacterAnimator yapar.
public class CharacterFacing : MonoBehaviour
{
    [SerializeField] private CharacterLook look; // bu karakterin görünüş kartı

    private Rigidbody2D rb;     // gövde

    public CharacterLook Look => look;
    public Facing Direction { get; private set; } = Facing.Front; // başlangıçta öne baksın

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Kartı oyun sırasında değiştir (spawner her müşteriye rastgele kart verecek).
    public void SetLook(CharacterLook newLook)
    {
        look = newLook;
    }

    private void Update()
    {
        Vector2 v = rb.linearVelocity;       // ne tarafa gidiyor?
        if (v.magnitude >= 0.1f) Face(v);    // duruyorsa yönünü değiştirme
    }

    // Bu tarafa dön (örneğin vurduğu hırsıza, sildiği masaya).
    public void Face(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y)) // yana mı?
            Direction = direction.x > 0 ? Facing.Right : Facing.Left;
        else                                                 // yukarı ya da aşağı mı?
            Direction = direction.y > 0 ? Facing.Back : Facing.Front;
    }
}
