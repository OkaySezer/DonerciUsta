using System;
using System.Collections.Generic;
using UnityEngine;

// Oturan müşterinin beyni: basit bir durum makinesi (state machine).
//
//   WalkingToSeat ──vardı──▶ Seated ──doğru yemek──▶ Eating ──süre bitti, ödedi, tabak kirli──▶ Leaving ──kapıdan çıktı──▶ (yok olur)
//                              │
//                              └──sabrı bitti (ödemeden)──▶ Leaving
//
// Her an tek bir durumdadır; ne yapacağına o duruma bakarak karar verir.
//
// IInteractable: usta tezgahlarla nasıl etkileşiyorsa müşteriyle de öyle (E tuşu) etkileşir.
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(CharacterFacing))]
public class Customer : MonoBehaviour, IInteractable
{
    public enum State { WalkingToSeat, Seated, Eating, Leaving }

    [SerializeField] private float eatTime = 5f;            // yemeği kaç saniyede bitirir

    [Header("Sabır")]
    [SerializeField] private float patienceTime = 40f;      // oturduktan sonra en çok kaç saniye bekler
    [SerializeField, Range(0f, 1f)]
    private float wrongOrderPenalty = 0.25f;                // yanlış siparişte sabrın ne kadarı gider

    [SerializeField] private float catAnnoyance = 2f;       // masada kedi varken sabır kaç kat hızlı azalır

    [Header("Bahşiş")]
    [SerializeField] private int bigTip = 20;               // sabır yeşil bölgedeyken teslim
    [SerializeField] private int smallTip = 10;             // sabır sarı bölgedeyken teslim

    public State CurrentState { get; private set; }
    public Order Order { get; private set; } // ne istiyor?
    public float Patience { get; private set; } // 1 = sabır dolu, 0 = sabır bitti

    public event Action<float> PatienceChanged; // sabır değişince haber verir (sipariş kartı dinler)

    public Table Table => seat.Table;
    public bool IsWaiting => CurrentState == State.Seated; // oturdu, siparişini bekliyor
    public int TableNumber => seat.Table.Number; // hangi masada oturuyor?

    private CustomerSpawner shop; // dükkan bilgileri (yol bulucu, görevli, kasa, itibar, kapı)
    private PathFollower follower;
    private CharacterFacing facing;
    private CharacterAnimator animator;
    private Collider2D body;
    private OrderBubble bubble;
    private PatienceBar patienceBar;
    private Seat seat;            // bize ayrılan sandalye
    private float eatTimer;
    private int tip;              // yemek bitince masada bırakacağı bahşiş

    // Oturunca durulacak yer: sandalyenin tam üstü, bir tık önü.
    // (Ayak hizası sandalyeden azıcık aşağıda olunca sandalyenin ÖNÜNE çizilir.)
    private Vector3 SitPosition => seat.transform.position + Vector3.down * 0.01f;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        facing = GetComponent<CharacterFacing>();
        animator = GetComponent<CharacterAnimator>();
        body = GetComponent<Collider2D>();
        bubble = GetComponentInChildren<OrderBubble>(true);         // balon müşterinin içinde (çocuğu)
        patienceBar = GetComponentInChildren<PatienceBar>(true);    // çubuk da balonun içinde
    }

    // Spawner, müşteriyi oluşturur oluşturmaz çağırır.
    // (Prefab sahnedeki nesneleri tanıyamaz; dükkanın bilgilerini ona spawner verir.)
    public void Setup(CustomerSpawner shop, Order order)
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
            shop.ReportDone(this);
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
        switch (CurrentState)
        {
            case State.WalkingToSeat:
                if (shop.IsClosed) Leave(); // oturamadan dükkan kapandı, geri döner
                break;

            case State.Seated:
                // Beklerken sabır yavaş yavaş azalır. Masanın dibinde kedi varsa daha hızlı.
                float speed = seat.Table.HasCat ? catAnnoyance : 1f;
                bubble.SetAngry(seat.Table.HasCat);
                ChangePatience(-speed * Time.deltaTime / (patienceTime * shop.PatienceMultiplier));
                break;

            case State.Eating:
                eatTimer -= Time.deltaTime;
                if (eatTimer <= 0f)
                {
                    shop.Wallet.Add(Order.Price); // yemeğin parası doğrudan kasaya
                    shop.LeaveTip(tip, seat);     // bahşiş masada kalır, usta gelip toplar
                    seat.MakeDirty();         // masada kirli tabağını bırakır
                    Leave();
                }
                break;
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

        // Otur: yüzü masaya dönük olsun.
        facing.Face(seat.FacesRight ? Vector2.right : Vector2.left);
        animator.SetSitting(true);

        // Yürürken hayaletti (Trigger), kimseyi itmesin diye.
        // Oturunca katı olsun: usta içinden geçemesin.
        body.isTrigger = false;

        // Siparişini başının üstünde göster, sabır dolu başlasın.
        bubble.Show(Order);
        Patience = 1f;
        patienceBar.Set(Patience);
        shop.ReportOrderOpened(this); // ekrandaki şeride kart eklensin
        Debug.Log(name + " " + seat.transform.parent.name + " masasına oturdu.");
    }

    // Sabrı artır/azalt (amount eksi ise azalır). Biterse müşteri sinirlenip gider.
    private void ChangePatience(float amount)
    {
        Patience = Mathf.Clamp01(Patience + amount);
        patienceBar.Set(Patience);
        PatienceChanged?.Invoke(Patience);

        if (Patience <= 0f)
        {
            Debug.Log(name + " çok bekledi, sinirlenip ödemeden gidiyor!");
            shop.Reputation.LoseStar(); // dükkanın itibarı düşer
            CloseOrder();
            Leave();
        }
    }

    // Sipariş bitti (yemek geldi ya da vazgeçti): balonu ve ekrandaki kartı kaldır.
    private void CloseOrder()
    {
        bubble.Hide();
        shop.ReportOrderClosed(this);
    }

    private void Leave()
    {
        CurrentState = State.Leaving;
        animator.SetSitting(false);

        shop.ReportDone(this); // içerideki müşteri sayısı azalsın
        seat.Release();        // sandalye boşaldı, yeni müşteri oturabilir
        body.isTrigger = true; // yürürken yine hayalet

        // Kapının içine kadar A* ile yürü, sonra son adımda dışarı çık.
        List<Vector3> path = shop.Pathfinder.FindPath(transform.position, shop.DoorPoint);
        if (path != null) path.Add(shop.OutsidePoint);
        follower.Follow(path);
        Debug.Log(name + " kalktı, çıkıyor.");
    }

    // Sabır ne kadar kaldıysa o kadar bahşiş: yeşil bölge büyük, sarı küçük, kırmızı yok.
    private int CalculateTip()
    {
        if (Patience > 2f / 3f) return bigTip;
        if (Patience > 1f / 3f) return smallTip;
        return 0;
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
            // Yanlış sipariş: müşteri almaz ve sabrı bir parça birden düşer.
            Debug.Log(name + ": Bu benim siparişim değil!");
            shop.ReportOrderRejected();
            ChangePatience(-wrongOrderPenalty);
            return;
        }

        tip = Mathf.RoundToInt(CalculateTip() * shop.TipMultiplier); // ne kadar memnun? (yemeği bitirince bırakır)

        carry.Clear();          // ustanın eli boşalır
        CloseOrder();           // balon ve şeritteki kart kaybolur
        CurrentState = State.Eating;
        shop.ReportOrderServed();
        eatTimer = eatTime;     // yemek süresi başlar
        Debug.Log(name + " siparişini aldı, yiyor. (bahşiş: " + tip + ")");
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
