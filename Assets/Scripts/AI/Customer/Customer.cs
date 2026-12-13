using System.Collections.Generic;
using UnityEngine;

// Oturan müşterinin beyni.
// Şimdilik: boş sandalye iste → oraya yürü → otur → siparişini balonda göster → yemeğini teslim al.
// Bekleme (sabır), yeme süresi, ödeme ve çıkış sonraki adımlarda eklenecek.
//
// IInteractable: usta tezgahlarla nasıl etkileşiyorsa müşteriyle de öyle (E tuşu) etkileşir.
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(CharacterFacing))]
public class Customer : MonoBehaviour, IInteractable
{
    public enum State { WalkingToSeat, Seated, Eating, NoSeat }

    [SerializeField] private AStarPathfinder pathfinder; // yol bulucu (Grid üzerinde)
    [SerializeField] private SeatManager seatManager;    // kat görevlisi

    public State CurrentState { get; private set; }
    public Recipe Order { get; private set; } // ne istiyor?

    private PathFollower follower;
    private CharacterFacing facing;
    private SpriteRenderer sr;
    private Collider2D body;
    private OrderBubble bubble;
    private Seat seat; // bize ayrılan sandalye

    // Oturunca durulacak yer: sandalyenin tam üstü, bir tık önü.
    // (Ayak hizası sandalyeden azıcık aşağıda olunca sandalyenin ÖNÜNE çizilir.)
    private Vector3 SitPosition => seat.transform.position + Vector3.down * 0.01f;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        facing = GetComponent<CharacterFacing>();
        sr = GetComponent<SpriteRenderer>();
        body = GetComponent<Collider2D>();
        bubble = GetComponentInChildren<OrderBubble>(); // balon müşterinin içinde (çocuğu)
    }

    // Spawner, müşteriyi oluşturur oluşturmaz çağırır.
    // (Prefab sahnedeki nesneleri tanıyamaz; Grid'i ve görevliyi ona spawner söyler.)
    // Ne sipariş edeceğine de spawner menüden karar verir.
    public void Setup(AStarPathfinder pathfinder, SeatManager seatManager, Recipe order)
    {
        this.pathfinder = pathfinder;
        this.seatManager = seatManager;
        Order = order;
    }

    private void OnEnable()  { follower.Arrived += OnArrived; }  // "vardım" haberini dinle
    private void OnDisable() { follower.Arrived -= OnArrived; }  // dinlemeyi bırak

    private void Start()
    {
        // 1) Görevliden boş sandalye iste.
        seat = seatManager.ReserveFreeSeat();
        if (seat == null)
        {
            CurrentState = State.NoSeat;
            Debug.Log(name + ": boş yer yok.");
            return;
        }

        // 2) A*'a sandalyenin karesine giden yolu sor.
        List<Vector3> path = pathfinder.FindPath(transform.position, seat.transform.position);

        // 3) A* karenin ORTASINA kadar götürür; son adım olarak sandalyenin tam üstünü ekle.
        if (path != null) path.Add(SitPosition);

        CurrentState = State.WalkingToSeat;
        follower.Follow(path);
    }

    private void OnArrived()
    {
        CurrentState = State.Seated;

        // Oturma resmine geç: yüzü masaya dönük olsun.
        sr.sprite = seat.FacesRight ? facing.Look.sitRight : facing.Look.sitLeft;

        // Yürürken hayaletti (Trigger), kimseyi itmesin diye.
        // Oturunca katı olsun: usta içinden geçemesin.
        body.isTrigger = false;

        // Siparişini başının üstünde göster.
        bubble.Show(Order);
        Debug.Log(name + " " + seat.transform.parent.name + " masasına oturdu.");
    }

    // ---------- Teslim (E tuşu) ----------

    public float HoldTime => 0f; // tek basış yeter

    // Sadece oturup siparişini bekliyorsa ve ustanın elinde bir şey varsa teslim alınabilir.
    public bool CanInteract(PlayerCarry carry)
    {
        return CurrentState == State.Seated && carry.Items.Count > 0;
    }

    public void Interact(PlayerCarry carry)
    {
        if (!IsCorrectOrder(carry))
        {
            // Yanlış sipariş: müşteri almaz. (Sabır çubuğu gelince sabrı da azalacak.)
            Debug.Log(name + ": Bu benim siparişim değil!");
            return;
        }

        carry.Clear();          // ustanın eli boşalır
        bubble.Hide();          // balon kaybolur
        CurrentState = State.Eating;
        Debug.Log(name + " siparişini aldı, yiyor.");
    }

    // Ustanın elindeki, siparişle aynı mı? Sıraya bakmaz, malzemelere bakar.
    private bool IsCorrectOrder(PlayerCarry carry)
    {
        if (carry.Items.Count != Order.Ingredients.Count) return false; // eksik ya da fazla var

        foreach (Ingredient ingredient in Order.Ingredients)
        {
            if (!carry.Has(ingredient)) return false; // istenen bir malzeme elde yok
        }
        return true;
    }
}
