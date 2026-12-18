using System.Collections.Generic;
using UnityEngine;

// Hırsızın beyni (düşman NPC). Müşteri ve garson gibi bir durum makinesi.
//
//   Sneaking ──kasaya vardı──▶ Stealing ──parayı aldı──▶ Fleeing ──kapıdan çıktı──▶ (kaybolur)
//      └──────ustayı GÖRDÜ────────┴────────────────────────▲
//
//   Usta E ile vurunca:
//   Sneaking / Stealing / Fleeing ──vuruldu──▶ Stunned ──sersemliği geçti──▶ Fleeing
//   son vuruş ──▶ Fainted (yerde yatar) ──uyandı──▶ Leaving ──kapıdan çıktı──▶ (kaybolur)
//
// Ustayı "bilmez", GÖRMESİ gerekir: menzilinde olmalı ve arada engel olmamalı (Perception2D).
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(Perception2D))]
[RequireComponent(typeof(Knockback))]
[RequireComponent(typeof(ThiefEffects))]
[RequireComponent(typeof(CharacterAnimator))]
public class Thief : MonoBehaviour, IInteractable
{
    public enum State { Sneaking, Stealing, Fleeing, Stunned, Fainted, Leaving }

    [SerializeField] private float sneakSpeed = 2f;       // gizlice yürürken
    [SerializeField] private float fleeSpeed = 3.8f;      // kaçarken (ustanın hızı 5, yani yetişilebilir)
    [SerializeField] private float stealTime = 4f;        // kasayı kaç saniyede açar
    [SerializeField, Range(0f, 1f)] private float stealShare = 0.3f; // kasadaki paranın ne kadarını alır (0.3 = %30)
    [SerializeField] private float lookInterval = 0.2f;   // kaç saniyede bir etrafına bakar
    [SerializeField] private GameObject moneyBag;         // para çaldıysa başının üstünde görünen torba

    [Header("Dayak")]
    [SerializeField, Min(1)] private int hitsToFaint = 3; // kaçıncı vuruşta bayılır
    [SerializeField] private float stunTime = 0.6f;       // vurulunca kaç saniye sersemler
    [SerializeField] private float faintTime = 4f;        // kaç saniye baygın yatar

    public State CurrentState { get; private set; }
    public int Loot { get; private set; }                 // üstündeki çalıntı para

    private ThiefSpawner shop;   // dükkan bilgileri (yol bulucu, kasa, kapı, usta)
    private PathFollower follower;
    private Perception2D eyes;
    private Knockback knockback;
    private ThiefEffects effects;
    private CharacterAnimator animator;
    private float stealTimer;
    private float lookTimer;
    private float downTimer;     // sersemlik ya da baygınlık kaç saniye daha sürecek
    private int hitsTaken;
    private int recovered;       // vurarak geri aldığımız toplam para

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        eyes = GetComponent<Perception2D>();
        knockback = GetComponent<Knockback>();
        effects = GetComponent<ThiefEffects>();
        animator = GetComponent<CharacterAnimator>();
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
        switch (CurrentState)
        {
            case State.Sneaking:
                WatchForPlayer();
                break;

            case State.Stealing:
                WatchForPlayer();
                if (CurrentState != State.Stealing) break; // ustayı gördü, kaçıyor
                stealTimer -= Time.deltaTime;
                if (stealTimer <= 0f) TakeMoney();
                break;

            case State.Stunned:
                downTimer -= Time.deltaTime;
                if (downTimer <= 0f) Flee();
                break;

            case State.Fainted:
                downTimer -= Time.deltaTime;
                if (downTimer <= 0f) WakeUp();
                break;
        }
    }

    private void WatchForPlayer()
    {
        if (!SeesPlayer()) return;
        shop.Announce("Hırsız seni görünce kaçtı!", true);
        Flee();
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
            animator.SetWorking(true); // kasayı kurcalıyor
            shop.Register.SetAlarm(true);
            shop.Announce("Hırsız kasada, koş!", false);
        }
        else // Fleeing ya da Leaving: kapıdan çıktı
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
        animator.SetWorking(false);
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

    // ---------- Dayak (E tuşu) ----------

    public float HoldTime => 0f; // her basış bir vuruş

    // Ustanın elinde ne olduğu fark etmez. Baygınken de vurulabilir, sadece utana utana giderken dokunmuyoruz.
    public bool CanInteract(PlayerCarry carry)
    {
        return CurrentState != State.Leaving;
    }

    public void Interact(PlayerCarry carry)
    {
        if (knockback.IsPushing) return; // daha savruluyor, art arda sayılmasın

        effects.ShowHit();
        shop.ReportHit();
        if (CurrentState == State.Fainted) return; // yerdeyken vurmak eğlencelik: para ya da süre vermez

        hitsTaken++;
        DropMoney();
        animator.SetWorking(false);
        shop.Register.SetAlarm(false);
        follower.Stop();
        knockback.Push(transform.position - carry.transform.position, shop.Pathfinder); // ustadan uzağa

        if (hitsTaken >= hitsToFaint) Faint();
        else
        {
            CurrentState = State.Stunned;
            downTimer = stunTime;
            string money = recovered > 0 ? " " + recovered + " lira kurtardın." : "";
            shop.Announce($"Vurdun! ({hitsTaken}/{hitsToFaint}){money}", true);
        }
    }

    // Her vuruşta paranın eşit bir kısmı kasaya döner, son vuruşta kalanın hepsi.
    private void DropMoney()
    {
        int hitsLeft = Mathf.Max(1, hitsToFaint - hitsTaken + 1); // bu vuruş dahil
        int dropped = Mathf.CeilToInt((float)Loot / hitsLeft);
        if (dropped <= 0) return;

        Loot -= dropped;
        recovered += dropped;
        shop.Wallet.Add(dropped);
        moneyBag.SetActive(Loot > 0);
    }

    private void Faint()
    {
        CurrentState = State.Fainted;
        downTimer = faintTime;
        effects.ShowFaint();
        shop.ReportFainted();
        shop.Announce(recovered > 0 ? $"Hırsız bayıldı! {recovered} lira kurtardın." : "Hırsız çalamadan bayıldı!", true);
    }

    private void WakeUp()
    {
        effects.ShowWakeUp();
        CurrentState = State.Leaving;
        GoToExit(sneakSpeed); // başı önde, yavaşça dükkandan çıkar
    }
}
