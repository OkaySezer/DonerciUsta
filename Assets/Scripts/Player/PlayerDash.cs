using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Atılma: Space'e basınca usta kısa bir an çok hızlı gider. Her atılma 1 stamina harcar, stamina zamanla dolar.
// Tuşa azıcık ERKEN basılırsa (bekleme bitmeden ya da stamina dolmadan) basış unutulmaz, hazır olunca atılır. Buna "input buffer" denir.
[RequireComponent(typeof(PlayerMovement))]
public class PlayerDash : MonoBehaviour
{
    [SerializeField] private InputActionReference dashAction; // Space / gamepad X
    [SerializeField] private float dashSpeed = 14f;
    [SerializeField] private float duration = 0.15f;          // kaç saniye sürer
    [SerializeField] private float cooldown = 0.35f;          // iki atılma arası en az bekleme
    [SerializeField] private float bufferTime = 0.2f;         // erken basış kaç saniye hatırlanır

    [Header("Stamina")]
    [SerializeField, Min(1)] private int maxStamina = 3;      // doluyken art arda kaç kez atılabilir
    [SerializeField] private float staminaPerSecond = 0.6f;   // saniyede ne kadar dolar
    [SerializeField] private float refillDelay = 0.5f;        // atıldıktan kaç saniye sonra dolmaya başlar

    private PlayerMovement movement;
    private float dashTimer;     // > 0 ise şu an atılıyor
    private float cooldownTimer; // > 0 ise henüz hazır değil
    private float bufferTimer;   // > 0 ise bekleyen bir basış var
    private float refillTimer;   // > 0 ise stamina henüz dolmaya başlamadı

    public bool IsDashing => dashTimer > 0f;
    public Vector2 Velocity { get; private set; }
    public float Duration => duration;
    public float Stamina { get; private set; }                // 0 ile maxStamina arası (küsuratlı: 1.4 gibi)

    public event Action<float> StaminaChanged; // stamina azaldı ya da doldu (gösterge dinler)
    public event Action Dashed;    // atılma başladı (iz efekti dinler)
    public event Action Exhausted; // tuşa basıldı ama stamina yok (gösterge kırmızı yanar)

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        Stamina = maxStamina;
    }

    private void OnEnable()  { dashAction.action.Enable(); }
    private void OnDisable() { dashAction.action.Disable(); }

    private void Update()
    {
        if (Time.timeScale == 0f) return; // oyun durmuşken basılan sayılmaz
        if (!dashAction.action.WasPressedThisFrame()) return;

        bufferTimer = bufferTime;
        if (Stamina < 1f) Exhausted?.Invoke();
    }

    // Fizik adımında sayar: bilgisayar hızlı da olsa yavaş da olsa atılma mesafesi aynı kalır.
    private void FixedUpdate()
    {
        dashTimer -= Time.fixedDeltaTime;
        cooldownTimer -= Time.fixedDeltaTime;
        bufferTimer -= Time.fixedDeltaTime;

        Refill();

        if (bufferTimer > 0f && cooldownTimer <= 0f && Stamina >= 1f) StartDash();
    }

    private void Refill()
    {
        refillTimer -= Time.fixedDeltaTime;
        if (refillTimer <= 0f) SetStamina(Stamina + staminaPerSecond * Time.fixedDeltaTime);
    }

    // Stamina sadece buradan değişir. Zaten doluysa değer aynı kalır, kimseye haber gitmez.
    private void SetStamina(float value)
    {
        value = Mathf.Clamp(value, 0f, maxStamina);
        if (value == Stamina) return;
        Stamina = value;
        StaminaChanged?.Invoke(Stamina);
    }

    private void StartDash()
    {
        SetStamina(Stamina - 1f);
        refillTimer = refillDelay;
        bufferTimer = 0f;
        dashTimer = duration;
        cooldownTimer = cooldown;
        Velocity = movement.Direction * dashSpeed;
        Dashed?.Invoke();
    }
}
