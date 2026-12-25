using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random; // System'in de Random'ı var, Unity'ninkini kullan

// "Dükkanın kapısı": belli aralıklarla kapının dışında yeni müşteri oluşturur.
// Her müşteriye görünüş kartlarından rastgele birini ve menüden rastgele bir sipariş verir.
// Müşterilerin ihtiyaç duyduğu dükkan bilgilerini (yol bulucu, görevli, kasa, itibar, kapı) de o tutar.
public class CustomerSpawner : MonoBehaviour
{
    [SerializeField] private Customer customerPrefab;   // müşteri kalıbı
    [SerializeField] private CharacterLook[] looks;     // müşteri tipleri
    [SerializeField] private Recipe[] menu;             // bu dükkanın menüsü

    [Header("Dükkan")]
    [SerializeField] private GameStateManager game;     // bugünün ayarları (müşteri sıklığı, sabır)
    [SerializeField] private AStarPathfinder pathfinder;
    [SerializeField] private SeatManager seatManager;
    [SerializeField] private Wallet wallet;             // kasa
    [SerializeField] private Reputation reputation;     // dükkanın yıldızları
    [SerializeField] private Transform door;            // kapının İÇ tarafı (çıkarken buraya yürünür)

    [SerializeField] private float firstDelay = 2f;     // oyun başlayınca ilk müşteri (sonrakiler gün kartından)
    [SerializeField] private TipPickup tipPrefab;       // masada bırakılan bahşiş
    [SerializeField] private Upgrade patienceUpgrade;   // "Güler Yüz" güçlendirmesi
    [SerializeField] private Upgrade tipUpgrade;        // "Bahşiş Kavanozu" güçlendirmesi

    [SerializeField] private float tipSideOffset = 0.42f; // bahşiş masanın ortasından ne kadar yana bırakılır

    private float timer;
    private int spawnCount;
    private readonly HashSet<Customer> inside = new HashSet<Customer>(); // işi bitmemiş müşteriler

    public int InsideCount => inside.Count;
    public event Action InsideChanged; // müşteri sayısı değişince (kapanış paneli dinler)

    // Müşteri yemeğini bitirip ya da vazgeçip kalkınca bildirir.
    public void ReportDone(Customer customer)
    {
        if (inside.Remove(customer)) InsideChanged?.Invoke();
    }

    // Bu masada siparişini bekleyen müşteri var mı?
    public bool HasWaiting(Table table)
    {
        foreach (Customer customer in inside)
            if (customer.IsWaiting && customer.Table == table) return true;
        return false;
    }

    // Bekleyen müşterisi olan rastgele bir masa (except hariç). Yoksa null. Kedi buradan masa seçer.
    public Table FindWaitingTable(Table except)
    {
        List<Table> tables = new List<Table>();
        foreach (Customer customer in inside)
            if (customer.IsWaiting && customer.Table != except) tables.Add(customer.Table);
        return tables.Count == 0 ? null : tables[Random.Range(0, tables.Count)];
    }

    public int LooseTips { get; private set; } // masalarda duran, toplanmamış bahşiş sayısı
    public event Action TipsChanged;

    // Müşteri kalkarken bahşişini masanın kendi tarafına bırakır.
    public void LeaveTip(int amount, Seat seat)
    {
        if (amount <= 0) return; // çok bekleyen müşteri bahşiş vermez

        float side = seat.FacesRight ? -1f : 1f;
        Vector3 place = seat.Table.transform.position + new Vector3(side * tipSideOffset, -0.02f, 0f);
        TipPickup tip = Instantiate(tipPrefab, place, Quaternion.identity);
        tip.Setup(amount, wallet);
        tip.Collected += OnTipCollected;
        LooseTips++;
        TipsChanged?.Invoke();
    }

    private void OnTipCollected(TipPickup tip)
    {
        LooseTips--;
        TipsChanged?.Invoke();
    }

    // Müşteriler bunları buradan okur.
    public bool IsClosed => game.State == GameStateManager.GameState.Closing; // kapandıysa yeni müşteri oturmaz
    public AStarPathfinder Pathfinder => pathfinder;
    public SeatManager SeatManager => seatManager;
    public Wallet Wallet => wallet;
    public Reputation Reputation => reputation;
    public float PatienceMultiplier => game.Day.PatienceMultiplier * patienceUpgrade.Multiplier; // gün azaltır, güçlendirme artırır
    public float TipMultiplier => tipUpgrade.Multiplier;
    public Vector3 DoorPoint => door.position;       // kapının içi
    public Vector3 OutsidePoint => transform.position; // kapının dışı (doğulan ve kaybolunan yer)

    // Sipariş haberleri: ekrandaki sipariş şeridi (OrderBoard) bunları dinler.
    public event Action<Customer> OrderOpened;  // müşteri oturdu, sipariş verdi
    public event Action<Customer> OrderClosed;  // yemeği geldi ya da sinirlenip gitti

    public event Action OrderServed;            // doğru sipariş teslim edildi
    public event Action OrderRejected;          // yanlış sipariş getirildi

    public void ReportOrderOpened(Customer customer) { OrderOpened?.Invoke(customer); }
    public void ReportOrderClosed(Customer customer) { OrderClosed?.Invoke(customer); }

    public void ReportOrderServed() { OrderServed?.Invoke(); }
    public void ReportOrderRejected() { OrderRejected?.Invoke(); }

    private void Start()
    {
        timer = firstDelay;
    }

    private void Update()
    {
        if (IsClosed) return; // dükkan kapandı, kimse gelmez

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = Random.Range(game.Day.MinCustomerDelay, game.Day.MaxCustomerDelay); // bir sonraki müşteriye kadar süre

        if (seatManager.FreeCount == 0) return;   // yer yoksa kimseyi gönderme
        Spawn();
    }

    private void Spawn()
    {
        Customer customer = Instantiate(customerPrefab, OutsidePoint, Quaternion.identity);
        spawnCount++;
        customer.name = "Musteri " + spawnCount; // Hierarchy'de "Musteri 1, 2, 3..." görünsün

        Recipe recipe = menu[Random.Range(0, menu.Length)]; // menüden rastgele bir yemek
        Order order = new Order(recipe, game.Day.Extras, game.Day.ExtraChance); // + canının istediği ekstralar
        customer.Setup(this, order);
        inside.Add(customer);
        InsideChanged?.Invoke();

        CharacterLook look = looks[Random.Range(0, looks.Length)];
        customer.GetComponent<CharacterFacing>().SetLook(look);
    }

    // Scene'de kapının dışını (mor) ve içini (mavi) göster.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireCube(transform.position, new Vector3(0.6f, 0.6f, 0f));
        if (door != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(door.position, new Vector3(0.6f, 0.6f, 0f));
        }
    }
}
