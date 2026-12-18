using UnityEngine;
using UnityEngine.InputSystem;

// Ustayı yürütür. Usta bir anda fırlamaz: kısa sürede hızlanır, tuşu bırakınca kısa sürede durur.
// Atılma (PlayerDash) sürerken hızı o belirler.
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction; // hangi tuşlar
    [SerializeField] private float speed = 5f;                // en yüksek yürüme hızı
    [SerializeField] private Upgrade speedUpgrade;            // "Hızlı Ayakkabı" güçlendirmesi

    [Header("His")]
    [SerializeField] private float accelerationTime = 0.12f;  // durmaktan tam hıza kaç saniyede çıkar
    [SerializeField] private float stopTime = 0.08f;          // tam hızdan kaç saniyede durur
    [SerializeField] private AnimationCurve speedCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f); // hızlanmanın şekli

    private Rigidbody2D rb;      // ustanın gövdesi
    private PlayerDash dash;
    private Vector2 moveInput;   // basılan yön
    private float charge;        // hızlanma ne kadar doldu: 0 = duruyor, 1 = tam hız

    // Ustanın son yürüdüğü yön. Dururken atılırsa bu yöne atılır.
    public Vector2 Direction { get; private set; } = Vector2.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        dash = GetComponent<PlayerDash>();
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
        UpdateCharge();

        if (dash != null && dash.IsDashing) rb.linearVelocity = dash.Velocity;
        else rb.linearVelocity = Direction * (speed * speedUpgrade.Multiplier * speedCurve.Evaluate(charge));
    }

    // Tuş basılıyken "charge" dolar, bırakınca boşalır.
    private void UpdateCharge()
    {
        float strength = Mathf.Min(moveInput.magnitude, 1f); // klavyede 0 ya da 1, gamepad çubuğunda arası da olur

        if (strength > 0.1f)
        {
            Vector2 newDirection = moveInput.normalized;
            if (Vector2.Dot(newDirection, Direction) < -0.1f) charge = 0f; // ters yöne döndü: baştan hızlan
            Direction = newDirection;
            charge = Mathf.MoveTowards(charge, strength, Time.fixedDeltaTime / accelerationTime);
        }
        else
        {
            charge = Mathf.MoveTowards(charge, 0f, Time.fixedDeltaTime / stopTime);
        }
    }
}
