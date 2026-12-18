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
        target = null;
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
        target = null;

        IInteractable nearest = FindNearest();
        if (nearest == null || !nearest.CanInteract(carry)) return;

        if (nearest.HoldTime <= 0f)
        {
            nearest.Interact(carry);  // tek basış yeter
        }
        else
        {
            target = nearest;         // basılı tutmaya başladı
            holdTimer = 0f;
        }
    }

    // E basılı tutulurken her karede
    private void ContinueHold()
    {
        // Tuşu bıraktı ya da tezgahtan uzaklaştı: iptal
        if (!interactAction.action.IsPressed() || FindNearest() != target)
        {
            target = null;
            return;
        }

        holdTimer += Time.deltaTime;  // geçen süreyi ekle
        if (holdTimer >= target.HoldTime)
        {
            target.Interact(carry);   // çubuk doldu!
            target = null;
        }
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
