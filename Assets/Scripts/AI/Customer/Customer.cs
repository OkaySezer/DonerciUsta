using UnityEngine;

// Oturan müşterinin beyni (ilk hali).
// Şimdilik: boş sandalye iste → oraya yürü → var.
// Sipariş, bekleme, yeme, ödeme durumları sonraki adımlarda eklenecek.
[RequireComponent(typeof(PathFollower))]
public class Customer : MonoBehaviour
{
    public enum State { WalkingToSeat, Seated, NoSeat }

    [SerializeField] private AStarPathfinder pathfinder; // yol bulucu (Grid üzerinde)
    [SerializeField] private SeatManager seatManager;    // kat görevlisi

    public State CurrentState { get; private set; }

    private PathFollower follower;
    private Seat seat; // bize ayrılan sandalye

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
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

        // 2) A*'a sandalyeye giden yolu sor, 3) yolu takipçiye ver.
        CurrentState = State.WalkingToSeat;
        follower.Follow(pathfinder.FindPath(transform.position, seat.transform.position));
    }

    private void OnArrived()
    {
        CurrentState = State.Seated;
        Debug.Log(name + " " + seat.transform.parent.name + " masasına oturdu.");
    }
}
