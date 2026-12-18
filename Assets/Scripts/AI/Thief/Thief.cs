using System.Collections.Generic;
using UnityEngine;

// Hırsızın beyni (düşman NPC). Müşteri ve garson gibi bir durum makinesi.
//
//   Sneaking ──kasaya vardı──▶ Stealing ──süre doldu, parayı aldı──▶ Fleeing ──kapıdan çıktı──▶ (kaybolur)
//      │                          │                                    ▲  │
//      └──────ustayı GÖRDÜ────────┴────────────────────────────────────┘  └──usta E'ye bastı──▶ Caught
//
// Ustayı "bilmez", GÖRMESİ gerekir: menzilinde olmalı ve arada engel olmamalı (Perception2D).
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(Perception2D))]
public class Thief : MonoBehaviour, IInteractable
{
    public enum State { Sneaking, Stealing, Fleeing, Caught }

    [SerializeField] private float sneakSpeed = 2f;       // gizlice yürürken
    [SerializeField] private float fleeSpeed = 3.8f;      // kaçarken (ustanın hızı 5, yani yetişilebilir)
    [SerializeField] private float stealTime = 4f;        // kasayı kaç saniyede açar
    [SerializeField, Range(0f, 1f)] private float stealShare = 0.3f; // kasadaki paranın ne kadarını alır (0.3 = %30)
    [SerializeField] private float lookInterval = 0.2f;   // kaç saniyede bir etrafına bakar
    [SerializeField] private GameObject moneyBag;         // para çaldıysa başının üstünde görünen torba

    public State CurrentState { get; private set; }
    public int Loot { get; private set; }                 // üstündeki çalıntı para

    private ThiefSpawner shop;   // dükkan bilgileri (yol bulucu, kasa, kapı, usta)
    private PathFollower follower;
    private Perception2D eyes;
    private float stealTimer;
    private float lookTimer;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        eyes = GetComponent<Perception2D>();
        moneyBag.SetActive(false);
    }

    private void OnEnable()  { follower.Arrived += OnArrived; }
    private void OnDisable() { follower.Arrived -= OnArrived; }

    // Hırsızı oluşturan ThiefSpawner çağırır: dükkan bilgilerini ve kasaya giden yolu verir.
    public void Setup(ThiefSpawner shop, List<Vector3> pathToRegister)
    {
        this.shop = shop;
        CurrentState = State.Sneaking;
        follower.SetSpeed(sneakSpeed);
        follower.Follow(pathToRegister);
    }

    private void Update()
    {
        // Sadece gizlenirken ve çalarken ustadan korkar; kaçarken zaten kaçıyor.
        if (CurrentState != State.Sneaking && CurrentState != State.Stealing) return;

        if (SeesPlayer())
        {
            shop.Announce("Hırsız seni görünce kaçtı!", true);
            Flee();
            return;
        }

        if (CurrentState == State.Stealing)
        {
            stealTimer -= Time.deltaTime;
            if (stealTimer <= 0f) TakeMoney();
        }
    }

    // Her karede değil, belli aralıklarla bakar (hem daha ucuz hem daha insancıl).
    private bool SeesPlayer()
    {
        lookTimer -= Time.deltaTime;
        if (lookTimer > 0f) return false;
        lookTimer = lookInterval;
        return eyes.CanSee(shop.PlayerCollider);
    }

    // PathFollower "vardım" dediğinde: nereye vardığımız durumumuza bağlı.
    private void OnArrived()
    {
        if (CurrentState == State.Sneaking)
        {
            CurrentState = State.Stealing;
            stealTimer = stealTime;
            shop.Register.SetAlarm(true);
            shop.Announce("Hırsız kasada, koş!", false);
        }
        else // Fleeing ya da Caught: kapıdan çıktı
        {
            if (Loot > 0) shop.Announce("Hırsız " + Loot + " lirayla kaçtı!", false);
            Destroy(gameObject);
        }
    }

    private void TakeMoney()
    {
        int wanted = Mathf.RoundToInt(shop.Wallet.Money * stealShare * shop.StealMultiplier);
        Loot = shop.Wallet.Take(wanted);
        moneyBag.SetActive(Loot > 0);
        if (Loot > 0)
        {
            shop.Announce("Hırsız " + Loot + " lira çaldı, yakala!", false);
            shop.ReportRobbed();
        }
        Flee();
    }

    private void Flee()
    {
        CurrentState = State.Fleeing;
        GoToExit(fleeSpeed);
    }

    private void GoToExit(float speed)
    {
        shop.Register.SetAlarm(false);
        List<Vector3> path = shop.Pathfinder.FindPath(transform.position, shop.DoorPoint);
        if (path == null) path = new List<Vector3>();
        path.Add(shop.OutsidePoint);
        follower.SetSpeed(speed);
        follower.Follow(path);
    }

    // ---------- Yakalama (E tuşu) ----------

    public float HoldTime => 0f; // tek basış yeter

    // Ustanın elinde ne olduğu fark etmez; zaten yakalanmışsa tekrar yakalanamaz.
    public bool CanInteract(PlayerCarry carry)
    {
        return CurrentState != State.Caught;
    }

    public void Interact(PlayerCarry carry)
    {
        if (Loot > 0)
        {
            shop.Wallet.Add(Loot); // çalınan para kasaya döner
            shop.Announce("Yakaladın! " + Loot + " lira geri geldi.", true);
            Loot = 0;
        }
        else
        {
            shop.Announce("Hırsızı çalmadan yakaladın!", true);
        }

        shop.ReportCaught();
        moneyBag.SetActive(false);
        CurrentState = State.Caught;
        GoToExit(sneakSpeed); // başı önde, yavaşça dükkandan çıkar
    }
}
