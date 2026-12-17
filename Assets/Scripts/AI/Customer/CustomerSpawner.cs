using System;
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
    [SerializeField] private AStarPathfinder pathfinder;
    [SerializeField] private SeatManager seatManager;
    [SerializeField] private Wallet wallet;             // kasa
    [SerializeField] private Reputation reputation;     // dükkanın yıldızları
    [SerializeField] private Transform door;            // kapının İÇ tarafı (çıkarken buraya yürünür)

    [Header("Zamanlama (saniye)")]
    [SerializeField] private float firstDelay = 2f; // oyun başlayınca ilk müşteri
    [SerializeField] private float minDelay = 6f;   // sonrakiler arası en az
    [SerializeField] private float maxDelay = 10f;  // sonrakiler arası en çok

    private float timer;
    private int spawnCount;

    // Müşteriler bunları buradan okur.
    public AStarPathfinder Pathfinder => pathfinder;
    public SeatManager SeatManager => seatManager;
    public Wallet Wallet => wallet;
    public Reputation Reputation => reputation;
    public Vector3 DoorPoint => door.position;       // kapının içi
    public Vector3 OutsidePoint => transform.position; // kapının dışı (doğulan ve kaybolunan yer)

    // Sipariş haberleri: ekrandaki sipariş şeridi (OrderBoard) bunları dinler.
    public event Action<Customer> OrderOpened;  // müşteri oturdu, sipariş verdi
    public event Action<Customer> OrderClosed;  // yemeği geldi ya da sinirlenip gitti

    public void ReportOrderOpened(Customer customer) { OrderOpened?.Invoke(customer); }
    public void ReportOrderClosed(Customer customer) { OrderClosed?.Invoke(customer); }

    private void Start()
    {
        timer = firstDelay;
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = Random.Range(minDelay, maxDelay); // bir sonraki müşteriye kadar süre

        if (seatManager.FreeCount == 0) return;   // yer yoksa kimseyi gönderme
        Spawn();
    }

    private void Spawn()
    {
        Customer customer = Instantiate(customerPrefab, OutsidePoint, Quaternion.identity);
        spawnCount++;
        customer.name = "Musteri " + spawnCount; // Hierarchy'de "Musteri 1, 2, 3..." görünsün

        Recipe order = menu[Random.Range(0, menu.Length)]; // menüden rastgele bir sipariş
        customer.Setup(this, order);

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
