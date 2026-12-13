using System.Collections.Generic;
using UnityEngine;

// Oturan müşterinin beyni.
// Şimdilik: boş sandalye iste → oraya yürü → otur.
// Sipariş, bekleme, yeme, ödeme durumları sonraki adımlarda eklenecek.
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(CharacterFacing))]
public class Customer : MonoBehaviour
{
    public enum State { WalkingToSeat, Seated, NoSeat }

    [SerializeField] private AStarPathfinder pathfinder; // yol bulucu (Grid üzerinde)
    [SerializeField] private SeatManager seatManager;    // kat görevlisi

    public State CurrentState { get; private set; }

    private PathFollower follower;
    private CharacterFacing facing;
    private SpriteRenderer sr;
    private Collider2D body;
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
    }

    // Spawner, müşteriyi oluşturur oluşturmaz çağırır.
    // (Prefab sahnedeki nesneleri tanıyamaz; Grid'i ve görevliyi ona spawner söyler.)
    public void Setup(AStarPathfinder pathfinder, SeatManager seatManager)
    {
        this.pathfinder = pathfinder;
        this.seatManager = seatManager;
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
        Debug.Log(name + " " + seat.transform.parent.name + " masasına oturdu.");
    }
}
