using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction; // hangi tuşlar
    [SerializeField] private float speed = 5f;                // yürüme hızı

    [SerializeField] private Upgrade speedUpgrade;            // "Hızlı Ayakkabı" güçlendirmesi

    private Rigidbody2D rb;      // kutunun gövdesi
    private Vector2 moveInput;   // basılan yön

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();   // gövdeyi bul
    }

    private void OnEnable()
    {
        moveAction.action.Enable();         // tuşları dinlemeye başla
    }

    private void OnDisable()
    {
        moveAction.action.Disable();        // dinlemeyi bırak
    }

    private void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();   // yönü oku
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * (speed * speedUpgrade.Multiplier);   // gövdeyi o yöne yürüt
    }
}