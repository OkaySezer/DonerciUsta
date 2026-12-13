using UnityEngine;

// "Dükkanın kapısı": belli aralıklarla kapının dışında yeni müşteri oluşturur.
// Her müşteriye görünüş kartlarından rastgele birini verir.
public class CustomerSpawner : MonoBehaviour
{
    [SerializeField] private Customer customerPrefab;   // müşteri kalıbı
    [SerializeField] private CharacterLook[] looks;     // müşteri tipleri
    [SerializeField] private Recipe[] menu;             // bu dükkanın menüsü
    [SerializeField] private AStarPathfinder pathfinder;
    [SerializeField] private SeatManager seatManager;

    [Header("Zamanlama (saniye)")]
    [SerializeField] private float firstDelay = 2f; // oyun başlayınca ilk müşteri
    [SerializeField] private float minDelay = 6f;   // sonrakiler arası en az
    [SerializeField] private float maxDelay = 10f;  // sonrakiler arası en çok

    private float timer;
    private int spawnCount;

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
        Customer customer = Instantiate(customerPrefab, transform.position, Quaternion.identity);
        spawnCount++;
        customer.name = "Musteri " + spawnCount; // Hierarchy'de "Musteri 1, 2, 3..." görünsün
        Recipe order = menu[Random.Range(0, menu.Length)]; // menüden rastgele bir sipariş
        customer.Setup(pathfinder, seatManager, order);

        CharacterLook look = looks[Random.Range(0, looks.Length)];
        customer.GetComponent<CharacterFacing>().SetLook(look);
    }

    // Scene'de kapı noktasını göster.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireCube(transform.position, new Vector3(0.6f, 0.6f, 0f));
    }
}
