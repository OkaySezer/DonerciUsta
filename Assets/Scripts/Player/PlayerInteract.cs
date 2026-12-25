using System;
using UnityEngine;
using UnityEngine.InputSystem;

// E'ye basılınca ustanın yakınındaki tezgahı bulur ve kullanır.
// Bazı tezgahlar tek basışla, bazıları (döner) basılı tutarak çalışır.
public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private InputActionReference interactAction;  // hangi tuş (E)
    [SerializeField] private float reach = 0.8f;                   // ne kadar uzağa erişebilir

    private PlayerCarry carry;      // ustanın elindekiler
    private IInteractable target;   // şu an E'ye basılı tutarak kullandığı tezgah (yoksa null)
    private float holdTimer;        // kaç saniyedir basılı tutuyor

    public event Action<IInteractable> HoldChanged; // bunu basılı tutmaya başladı (null = bıraktı)
    public event Action<IInteractable> Used;    // bir şeyi kullandı
    public event Action<PlayerCarry> PressedNothing; // E'ye bastı ama yakında kullanacak bir şey yok (kediyi çağırma)

    // Çubuğun doluluğu: 0 = boş, 1 = dolu
    public float HoldProgress => target == null ? 0f : holdTimer / target.HoldTime;

    private void Awake()
    {
        carry = GetComponent<PlayerCarry>();
    }

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.Disable();
        SetTarget(null);
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return; // oyun durmuşken (duraklatma, gün sonu) E çalışmasın

        if (interactAction.action.WasPressedThisFrame()) StartInteract();  // E'ye yeni bastı
        else if (target != null) ContinueHold();                           // basılı tutuyor
    }

    // E'ye ilk basıldığı an
    private void StartInteract()
    {
        SetTarget(null);

        IInteractable nearest = FindNearest();
        if (nearest == null) { PressedNothing?.Invoke(carry); return; }

        if (nearest.HoldTime <= 0f)
        {
            Use(nearest);             // tek basış yeter
        }
        else
        {
            SetTarget(nearest);       // basılı tutmaya başladı
            holdTimer = 0f;
        }
    }

    // E basılı tutulurken her karede
    private void ContinueHold()
    {
        // Tuşu bıraktı ya da tezgahtan uzaklaştı: iptal
        if (!interactAction.action.IsPressed() || FindNearest() != target)
        {
            SetTarget(null);
            return;
        }

        holdTimer += Time.deltaTime;  // geçen süreyi ekle
        if (holdTimer >= target.HoldTime)
        {
            Use(target);              // çubuk doldu!
            SetTarget(null);
        }
    }

    private void Use(IInteractable thing)
    {
        Used?.Invoke(thing);
        thing.Interact(carry);
    }

    // Basılı tuttuğu tezgahı değiştirir. Başlama ve bırakma anlarını haber verir.
    private void SetTarget(IInteractable newTarget)
    {
        if (newTarget == target) return;
        target = newTarget;
        HoldChanged?.Invoke(target);
    }

    // Ustanın çevresindeki, şu an kullanılabilen en yakın tezgahı bulur.
    // (Örn. elinde yemek varken: kirli masayı değil, yanındaki müşteriyi seçer.)
    private IInteractable FindNearest()
    {
        IInteractable nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, reach))
        {
            if (!hit.TryGetComponent(out IInteractable interactable)) continue;  // tezgah değilse geç
            if (!interactable.CanInteract(carry)) continue;                       // şu an kullanılamıyorsa geç

            float distance = Vector2.Distance(transform.position, hit.ClosestPoint(transform.position));
            if (distance < nearestDistance)
            {
                nearest = interactable;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    // Player seçiliyken erişim mesafesini Scene penceresinde sarı daire olarak gösterir
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, reach);
    }
}
