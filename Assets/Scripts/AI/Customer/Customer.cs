using System.Collections.Generic;
using UnityEngine;

// Oturan müşterinin beyni: basit bir durum makinesi (state machine).
//
//   WalkingToSeat ──vardı──▶ Seated ──doğru yemek──▶ Eating ──süre bitti, ödedi──▶ Leaving ──kapıdan çıktı──▶ (yok olur)
//
// Her an tek bir durumdadır; ne yapacağına o duruma bakarak karar verir.
// Sabır (bekleme süresi) sonraki adımda eklenecek.
//
// IInteractable: usta tezgahlarla nasıl etkileşiyorsa müşteriyle de öyle (E tuşu) etkileşir.
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(CharacterFacing))]
public class Customer : MonoBehaviour, IInteractable
{
    public enum State { WalkingToSeat, Seated, Eating, Leaving }

    [SerializeField] private float eatTime = 5f; // yemeği kaç saniyede bitirir

    public State CurrentState { get; private set; }
    public Recipe Order { get; private set; } // ne istiyor?

    private CustomerSpawner shop; // dükkan bilgileri (yol bulucu, görevli, kasa, kapı)
    private PathFollower follower;
    private CharacterFacing facing;
    private SpriteRenderer sr;
    private Collider2D body;
    private OrderBubble bubble;
    private Seat seat;            // bize ayrılan sandalye
    private float eatTimer;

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
    // (Prefab sahnedeki nesneleri tanıyamaz; dükkanın bilgilerini ona spawner verir.)
    public void Setup(CustomerSpawner shop, Recipe order)
    {
        this.shop = shop;
        Order = order;
    }

    private void OnEnable()  { follower.Arrived += OnArrived; }  // "vardım" haberini dinle
    private void OnDisable() { follower.Arrived -= OnArrived; }  // dinlemeyi bırak

    private void Start()
    {
        // 1) Görevliden boş sandalye iste.
        seat = shop.SeatManager.ReserveFreeSeat();
        if (seat == null)
        {
            Debug.Log(name + ": boş yer yok, gidiyor.");
            Destroy(gameObject); // daha kapıdan girmeden vazgeçti
            return;
        }

        // 2) A*'a sandalyenin karesine giden yolu sor.
        List<Vector3> path = shop.Pathfinder.FindPath(transform.position, seat.transform.position);

        // 3) A* karenin ORTASINA kadar götürür; son adım olarak sandalyenin tam üstünü ekle.
        if (path != null) path.Add(SitPosition);

        CurrentState = State.WalkingToSeat;
        follower.Follow(path);
    }

    private void Update()
    {
        if (CurrentState == State.Eating)
        {
            eatTimer -= Time.deltaTime;
            if (eatTimer <= 0f)
            {
                shop.Wallet.Add(Order.Price); // yemeğin parasını öde
                Leave();
            }
        }
    }

    // PathFollower "vardım" dediğinde: nereye vardığımız durumumuza bağlı.
    private void OnArrived()
    {
        if (CurrentState == State.WalkingToSeat) SitDown();
        else if (CurrentState == State.Leaving) Destroy(gameObject); // kapıdan çıktı, sahneden silinir
    }

    private void SitDown()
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

    private void Leave()
    {
        CurrentState = State.Leaving;

        seat.Release();        // sandalye boşaldı, yeni müşteri oturabilir
        body.isTrigger = true; // yürürken yine hayalet

        // Kapının içine kadar A* ile yürü, sonra son adımda dışarı çık.
        List<Vector3> path = shop.Pathfinder.FindPath(transform.position, shop.DoorPoint);
        if (path != null) path.Add(shop.OutsidePoint);
        follower.Follow(path);
        Debug.Log(name + " kalktı, çıkıyor.");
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
        eatTimer = eatTime;     // yemek süresi başlar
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
