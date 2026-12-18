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
// Kirli masaları "bilmez", GÖRMESİ gerekir: menzilinde olmalı ve arada engel olmamalı (Perception2D).
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(Perception2D))]
[RequireComponent(typeof(CharacterFacing))]
[RequireComponent(typeof(CharacterAnimator))]
public class Waiter : MonoBehaviour
{
    public enum State { Patrolling, Waiting, GoingToTable, Cleaning }

    [SerializeField] private AStarPathfinder pathfinder;  // yol bulucu (Grid üzerinde)
    [SerializeField] private float waitTime = 2f;         // gezinirken her noktada ne kadar durur
    [SerializeField] private float patrolRange = 5f;      // gezinmek için ne kadar uzağa gider
    [SerializeField] private float cleanTime = 3f;        // bir masayı kaç saniyede temizler
    [SerializeField] private float lookInterval = 0.25f;  // kaç saniyede bir etrafına bakar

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
    private float timer;        // bekleme / temizleme sayacı
    private float lookTimer;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        facing = GetComponent<CharacterFacing>();
        animator = GetComponent<CharacterAnimator>();
        eyes = GetComponent<Perception2D>();
        grid = pathfinder.GetComponent<GridManager>();
        tables = FindObjectsByType<Table>(FindObjectsSortMode.None); // oyun başında BİR KERE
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
                LookForDirtyTable();
                break;

            case State.Waiting:
                LookForDirtyTable();
                timer -= Time.deltaTime;
                if (CurrentState == State.Waiting && timer <= 0f) StartPatrol();
                break;

            case State.GoingToTable:
                if (!targetTable.HasDirtyPlate()) GiveUp(); // biz varmadan başkası temizledi
                break;

            case State.Cleaning:
                if (!targetTable.HasDirtyPlate()) { GiveUp(); break; }
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    targetTable.CleanAll();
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
        else if (CurrentState == State.GoingToTable)
        {
            CurrentState = State.Cleaning;
            timer = cleanTime;
            // Yüzünü masaya dön.
            facing.Face(targetTable.transform.position.x > transform.position.x ? Vector2.right : Vector2.left);
            animator.SetWorking(true); // silmeye başla
        }
    }

    // Belli aralıklarla etrafına bakar; GÖRDÜĞÜ kirli masalardan en yakınına gider.
    private void LookForDirtyTable()
    {
        lookTimer -= Time.deltaTime;
        if (lookTimer > 0f) return;
        lookTimer = lookInterval;

        Table nearest = null;
        float nearestDistance = Mathf.Infinity;
        foreach (Table table in tables)
        {
            if (!table.HasDirtyPlate()) continue;          // temiz masa ilgilendirmez
            if (!eyes.CanSee(table.Collider)) continue;   // menzil dışında ya da arada engel var

            float distance = Vector2.Distance(transform.position, table.transform.position);
            if (distance < nearestDistance)
            {
                nearest = table;
                nearestDistance = distance;
            }
        }

        if (nearest != null) GoToTable(nearest);
    }

    private void GoToTable(Table table)
    {
        // Kirli tabağın olduğu sandalyenin yerine git (masanın kendisi yürünemez bir kare).
        Seat dirtySeat = table.GetDirtySeat();
        List<Vector3> path = pathfinder.FindPath(transform.position, dirtySeat.transform.position);
        if (path == null) return; // oraya yol yok, belki sonra

        // Son adım: sandalyenin biraz önünde dur (sandalyenin arkasında kalıp gizlenmesin).
        path.Add(dirtySeat.transform.position + Vector3.down * 0.45f);

        targetTable = table;
        CurrentState = State.GoingToTable;
        follower.Follow(path);
        Debug.Log(name + " kirli masayı gördü: " + table.name);
    }

    private void StartPatrol()
    {
        // Yakınlarda rastgele yürünebilir bir kare seç ve oraya yürü.
        if (grid.TryGetRandomWalkable(transform.position, patrolRange, out Vector3 point))
        {
            List<Vector3> path = pathfinder.FindPath(transform.position, point);
            if (path != null && path.Count > 0)
            {
                CurrentState = State.Patrolling;
                follower.Follow(path);
                return;
            }
        }
        StartWaiting(); // uygun yer bulamadı, biraz bekleyip yine dener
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
