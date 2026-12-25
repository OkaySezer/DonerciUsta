using System.Collections.Generic;
using UnityEngine;

// Kedinin beyni. Müşteri, garson ve hırsız gibi bir durum makinesi.
//
//   GoingToTable ──vardı──▶ Annoying ──sıkıldı──▶ GoingToTable (başka masa)
//        │                     │
//        └──────"Pışt!"────────┴──▶ Leaving ──kapıdan çıktı──▶ (kaybolur)
//
// Masanın dibine oturunca o masadaki müşterilerin sabrı daha hızlı azalır.
// Usta E ile, garson da görürse yanına gidip kovar. Kimse kovmazsa birkaç masa gezip kendisi çıkar.
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(CharacterFacing))]
[RequireComponent(typeof(CharacterAnimator))]
public class Cat : MonoBehaviour, IInteractable
{
    public enum State { GoingToTable, Annoying, Leaving }

    [SerializeField] private float walkSpeed = 2.6f;
    [SerializeField] private float fleeSpeed = 5f;      // kovulunca
    [SerializeField] private float annoyTime = 9f;      // bir masada kaç saniye oturur
    [SerializeField] private float meowInterval = 3f;   // kaç saniyede bir miyavlar
    [SerializeField, Min(1)] private int maxTables = 2; // kovulmazsa en çok kaç masa gezer
    [SerializeField] private Vector2 sitOffset = new Vector2(0.15f, -0.75f); // masanın neresinde oturur
    [SerializeField] private SpeechBubble speech;       // "Miyav!"

    public State CurrentState { get; private set; }
    public Collider2D Collider { get; private set; }    // garson kediyi bununla "görür"

    private CatSpawner shop;   // dükkan bilgileri (yol bulucu, müşteriler, kapı)
    private PathFollower follower;
    private CharacterFacing facing;
    private CharacterAnimator animator;
    private Table table;       // gittiği ya da dibinde oturduğu masa
    private int tablesVisited;
    private float annoyTimer;
    private float meowTimer;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        facing = GetComponent<CharacterFacing>();
        animator = GetComponent<CharacterAnimator>();
        Collider = GetComponent<Collider2D>();
    }

    private void OnEnable()  { follower.Arrived += OnArrived; }
    private void OnDisable() { follower.Arrived -= OnArrived; }

    // Kediyi oluşturan CatSpawner çağırır.
    public void Setup(CatSpawner shop, Table firstTable)
    {
        this.shop = shop;
        GoToTable(firstTable);
    }

    private void Update()
    {
        if (CurrentState != State.Annoying) return;

        annoyTimer -= Time.deltaTime;
        meowTimer -= Time.deltaTime;
        if (meowTimer <= 0f) Meow();

        // Sıkıldı ya da masada kızdıracak kimse kalmadı.
        if (annoyTimer <= 0f || !shop.Customers.HasWaiting(table)) GoToNextTable();
    }

    private void GoToTable(Table newTable)
    {
        table = newTable;
        CurrentState = State.GoingToTable;

        // Masanın kendisi engel; önündeki boş kareye kadar A* ile yürü, son adımda dibine sokul.
        Vector3 sitPoint = table.transform.position + (Vector3)sitOffset;
        List<Vector3> path = shop.Pathfinder.FindPath(transform.position, shop.Pathfinder.NearestWalkable(sitPoint));
        if (path == null) { Leave(walkSpeed); return; } // oraya yol yok
        path.Add(sitPoint);

        follower.SetSpeed(walkSpeed);
        follower.Follow(path);
    }

    // PathFollower "vardım" dediğinde: nereye vardığımız durumumuza bağlı.
    private void OnArrived()
    {
        if (CurrentState == State.Leaving) { Destroy(gameObject); return; } // kapıdan çıktı

        CurrentState = State.Annoying;
        tablesVisited++;
        annoyTimer = annoyTime;
        table.HasCat = true; // bu masadakiler artık daha çabuk sinirlenir
        facing.Face(Vector2.right);
        animator.SetSitting(true);
        shop.ReportAnnoying();
        Meow();
    }

    private void Meow()
    {
        meowTimer = meowInterval;
        speech.Show("Miyav!");
        shop.ReportMeow();
    }

    private void GoToNextTable()
    {
        Table next = tablesVisited < maxTables ? shop.Customers.FindWaitingTable(table) : null;
        StandUp();
        if (next != null) GoToTable(next);
        else Leave(walkSpeed);
    }

    private void StandUp()
    {
        if (CurrentState == State.Annoying) table.HasCat = false; // masa rahatladı
        animator.SetSitting(false);
    }

    private void Leave(float speed)
    {
        CurrentState = State.Leaving;
        List<Vector3> path = shop.Pathfinder.FindPath(transform.position, shop.Customers.DoorPoint);
        if (path == null) path = new List<Vector3>();
        path.Add(shop.Customers.OutsidePoint);
        follower.SetSpeed(speed);
        follower.Follow(path);
    }

    // ---------- Kovma ----------

    // Usta da garson da bunu çağırır. who: "Pışt!" diyen kişi.
    public void Shoo(GameObject who)
    {
        if (CurrentState == State.Leaving) return; // zaten gidiyor

        who.GetComponentInChildren<SpeechBubble>().Show("Pışt pışt!");
        speech.Hide(); // miyavlaması yarım kalır
        shop.ReportShooed();
        StandUp();
        Leave(fleeSpeed);
    }

    public float HoldTime => 0f; // tek basış yeter

    // Ustanın eli dolu olsa da kovabilir.
    public bool CanInteract(PlayerCarry carry) { return CurrentState != State.Leaving; }

    public void Interact(PlayerCarry carry) { Shoo(carry.gameObject); }
}
