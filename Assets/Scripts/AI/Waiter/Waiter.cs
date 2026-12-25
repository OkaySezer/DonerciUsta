using System.Collections.Generic;
using UnityEngine;

// Garsonun beyni: masaları temizleyen yardımcı. Basit bir durum makinesi (state machine).
//
//   Patrolling ──vardı──▶ Waiting ──süre bitti──▶ Patrolling
//        │                   │
//        └──kirli masa GÖRDÜ─┴──▶ GoingToTable ──vardı──▶ Cleaning ──temizledi──▶ Waiting
//                                      │                     │
//                                      └──başkası temizledi──┴──▶ Waiting
//
//   Patrolling / Waiting ──kediyi GÖRDÜ──▶ ChasingCat ──yanına vardı, "Pışt pışt!"──▶ Waiting
//
// Kirli masaları "bilmez", GÖRMESİ gerekir: menzilinde olmalı ve arada engel olmamalı (Perception2D).
// Boşuna dolaşmaz: müşteri alan masalardan göremediği varsa gidip bakar, hepsini görüyorsa yerinde bekler.
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(Perception2D))]
[RequireComponent(typeof(CharacterFacing))]
[RequireComponent(typeof(CharacterAnimator))]
public class Waiter : MonoBehaviour
{
    public enum State { Patrolling, Waiting, GoingToTable, Cleaning, ChasingCat }

    [SerializeField] private AStarPathfinder pathfinder;  // yol bulucu (Grid üzerinde)
    [SerializeField] private float waitTime = 2f;         // bir masanın yanında en az ne kadar durur
    [SerializeField] private float cleanTime = 3f;        // bir masayı kaç saniyede temizler
    [SerializeField] private float lookInterval = 0.25f;  // kaç saniyede bir etrafına bakar

    [Header("Kedi")]
    [SerializeField] private CatSpawner cats;
    [SerializeField] private float noticeTime = 1f;       // kediyi kaç saniye görünce fark eder

    [Header("Güçlendirmeler")]
    [SerializeField] private Upgrade cleanUpgrade;        // "Çabuk Eller": temizleme süresi kısalır
    [SerializeField] private Upgrade sightUpgrade;        // "Keskin Göz": daha uzağı görür
    [SerializeField] private Upgrade speedUpgrade;        // "Patenli Garson": daha hızlı yürür

    public State CurrentState { get; private set; }

    private PathFollower follower;
    private CharacterFacing facing;
    private CharacterAnimator animator;
    private Perception2D eyes;
    private GridManager grid;
    private Table[] tables;     // dükkandaki masalar (bakabileceği şeyler)
    private Table targetTable;  // temizlemeye gittiği masa
    private Table tableToLeave; // az önce temizledi: sandalyenin önünden çekilmesi gereken masa
    private readonly Dictionary<Table, float> lastSeen = new Dictionary<Table, float>(); // masayı en son ne zaman gördü

    // Bir masaya bakarken durulabilecek yerler (masadan kaç kare ötede). Sandalyeler sağda solda, onları kapatmaz.
    private static readonly Vector2[] standOffsets =
    {
        new Vector2(0f, -2f), new Vector2(-1f, -2f), new Vector2(1f, -2f),
        new Vector2(0f, 2f), new Vector2(-1f, 2f), new Vector2(1f, 2f)
    };
    private float timer;        // bekleme / temizleme sayacı
    private float lookTimer;
    private float catSeenTime;  // kediyi kaç saniyedir görüyor
    private Cat targetCat;      // kovmaya gittiği kedi

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        facing = GetComponent<CharacterFacing>();
        animator = GetComponent<CharacterAnimator>();
        eyes = GetComponent<Perception2D>();
        grid = pathfinder.GetComponent<GridManager>();
        tables = FindObjectsByType<Table>(FindObjectsSortMode.None); // oyun başında BİR KERE
        foreach (Table table in tables) lastSeen[table] = -1f; // hiçbirini görmedi
    }

    private void OnEnable()  { follower.Arrived += OnArrived; }
    private void OnDisable() { follower.Arrived -= OnArrived; }

    private void Start()
    {
        // Güçlendirmeler günler arasında alınır, o yüzden gün başında bir kere uygulamak yeter.
        cleanTime *= cleanUpgrade.Multiplier;
        eyes.SetRange(eyes.Range * sightUpgrade.Multiplier);
        follower.SetSpeed(follower.Speed * speedUpgrade.Multiplier);

        StartWaiting();
    }

    private void Update()
    {
        switch (CurrentState)
        {
            case State.Patrolling:
                LookAround();
                break;

            case State.Waiting:
                LookAround();
                timer -= Time.deltaTime;
                if (CurrentState == State.Waiting && timer <= 0f) StartPatrol();
                break;

            case State.GoingToTable:
                if (!targetTable.HasDirtyPlate()) GiveUp(); // biz varmadan başkası temizledi
                break;

            case State.ChasingCat:
                if (!IsAnnoying(targetCat)) StopChasing(); // biz varmadan kalktı ya da usta kovdu
                break;

            case State.Cleaning:
                if (!targetTable.HasDirtyPlate()) { GiveUp(); break; }
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    targetTable.CleanAll();
                    tableToLeave = targetTable;
                    Debug.Log(name + " " + targetTable.name + " masasını temizledi.");
                    StartWaiting();
                }
                break;
        }
    }

    // PathFollower "vardım" dediğinde: nereye vardığımız durumumuza bağlı.
    private void OnArrived()
    {
        if (CurrentState == State.Patrolling) StartWaiting();
        else if (CurrentState == State.ChasingCat)
        {
            facing.Face(targetCat.transform.position - transform.position);
            targetCat.Shoo(gameObject);
            StartWaiting();
        }
        else if (CurrentState == State.GoingToTable)
        {
            CurrentState = State.Cleaning;
            timer = cleanTime;
            // Yüzünü masaya dön.
            facing.Face(targetTable.transform.position.x > transform.position.x ? Vector2.right : Vector2.left);
            animator.SetWorking(true); // silmeye başla
        }
    }

    // Belli aralıklarla etrafına bakar. Önce işi (kirli masa), iş yoksa kedi.
    private void LookAround()
    {
        lookTimer -= Time.deltaTime;
        if (lookTimer > 0f) return;
        lookTimer = lookInterval;

        if (!LookForDirtyTable()) LookForCat();
    }

    // Kediyi yeterince uzun süre GÖRÜRSE fark eder; masanın dibine oturduysa kovmaya gider.
    private void LookForCat()
    {
        Cat cat = cats.Current;
        if (cat == null || cat.CurrentState == Cat.State.Leaving || !eyes.CanSee(cat.Collider))
        {
            catSeenTime = 0f;
            return;
        }
        catSeenTime += lookInterval;
        if (catSeenTime < noticeTime || !IsAnnoying(cat)) return; // daha fark etmedi ya da kedi hâlâ yürüyor

        catSeenTime = 0f;
        ChaseCat(cat);
    }

    private void ChaseCat(Cat cat)
    {
        Vector3 place = pathfinder.NearestWalkable(cat.transform.position);
        List<Vector3> path = pathfinder.FindPath(transform.position, place);
        if (path == null) return; // oraya yol yok

        // Son adım: kedinin üstüne basma, geldiği tarafta yanında dur.
        float side = transform.position.x > cat.transform.position.x ? 0.7f : -0.7f;
        path.Add(cat.transform.position + Vector3.right * side);

        targetCat = cat;
        CurrentState = State.ChasingCat;
        follower.Follow(path);
        Debug.Log(name + " kediyi gördü, kovmaya gidiyor.");
    }

    private static bool IsAnnoying(Cat cat) { return cat != null && cat.CurrentState == Cat.State.Annoying; }

    private void StopChasing()
    {
        follower.Stop();
        StartWaiting();
    }

    // GÖRDÜĞÜ kirli masalardan en yakınına gider. Gidecek masa bulduysa true.
    private bool LookForDirtyTable()
    {
        Table nearest = null;
        float nearestDistance = Mathf.Infinity;
        foreach (Table table in tables)
        {
            if (!eyes.CanSee(table.Collider)) continue;   // menzil dışında ya da arada engel var
            lastSeen[table] = Time.time;                  // bu masaya baktı, aklına yaz
            if (!table.HasDirtyPlate()) continue;         // temiz masa ilgilendirmez

            float distance = Vector2.Distance(transform.position, table.transform.position);
            if (distance < nearestDistance)
            {
                nearest = table;
                nearestDistance = distance;
            }
        }

        return nearest != null && GoToTable(nearest);
    }

    private bool GoToTable(Table table)
    {
        // Kirli tabağın olduğu sandalyenin yerine git (masanın kendisi yürünemez bir kare).
        Seat dirtySeat = table.GetDirtySeat();
        List<Vector3> path = pathfinder.FindPath(transform.position, dirtySeat.transform.position);
        if (path == null) return false; // oraya yol yok, belki sonra

        // Son adım: sandalyenin biraz önünde dur (sandalyenin arkasında kalıp gizlenmesin).
        path.Add(dirtySeat.transform.position + Vector3.down * 0.45f);

        targetTable = table;
        CurrentState = State.GoingToTable;
        follower.Follow(path);
        Debug.Log(name + " kirli masayı gördü: " + table.name);
        return true;
    }

    // Beklemesi bitti: gidip bakması gereken bir masa var mı?
    private void StartPatrol()
    {
        Table table = ChooseTableToCheck();
        if (table == null) table = tableToLeave; // bakacak yer yok: bari sandalyenin önünden çekil
        tableToLeave = null;

        if (table != null && TryFindPathNextTo(table, out List<Vector3> path))
        {
            CurrentState = State.Patrolling;
            follower.Follow(path);
            return;
        }
        StartWaiting(); // her şey gözünün önünde, boşuna dolaşma
    }

    // Müşteri alan ama şu an GÖREMEDİĞİ masalardan, en uzun süredir bakmadığını seçer. Yoksa null.
    private Table ChooseTableToCheck()
    {
        Table oldest = null;
        foreach (Table table in tables)
        {
            if (!table.InUse) continue;                 // boş masaya bakmaya gerek yok
            if (eyes.CanSee(table.Collider)) continue;  // zaten görüyor
            if (oldest == null || lastSeen[table] < lastSeen[oldest]) oldest = table;
        }
        return oldest;
    }

    // Masanın çevresindeki yürünebilir yerlerden en yakınına yol bulur.
    private bool TryFindPathNextTo(Table table, out List<Vector3> path)
    {
        path = null;
        float nearest = Mathf.Infinity;
        Vector3 best = Vector3.zero;
        foreach (Vector2 offset in standOffsets)
        {
            Vector3Int cell = grid.WorldToCell(table.transform.position + (Vector3)offset);
            if (!grid.IsWalkable(cell)) continue;

            Vector3 point = grid.CellToWorld(cell);
            float distance = Vector2.Distance(transform.position, point);
            if (distance < nearest)
            {
                nearest = distance;
                best = point;
            }
        }
        if (nearest == Mathf.Infinity) return false;

        path = pathfinder.FindPath(transform.position, best);
        return path != null && path.Count > 0;
    }

    private void StartWaiting()
    {
        CurrentState = State.Waiting;
        timer = waitTime;
        animator.SetWorking(false);
    }

    private void GiveUp()
    {
        Debug.Log(name + ": " + targetTable.name + " zaten temizlenmiş.");
        follower.Stop();
        StartWaiting();
    }
}
