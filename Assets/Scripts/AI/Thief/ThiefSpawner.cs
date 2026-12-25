using System;
using System.Collections.Generic;
using UnityEngine;

// "Arka kapı": gün kartında yazan aralıklarla hırsız gönderir. Aynı anda en fazla bir hırsız olur.
// Hırsızın ihtiyaç duyduğu dükkan bilgilerini (yol bulucu, kasa, kapı, usta) de o tutar.
// Bu nesnenin kendi yeri kapının DIŞIDIR: hırsız burada doğar ve kaçınca burada kaybolur.
public class ThiefSpawner : MonoBehaviour
{
    [SerializeField] private Thief thiefPrefab;
    [SerializeField] private GameStateManager game;
    [SerializeField] private AStarPathfinder pathfinder;
    [SerializeField] private Wallet wallet;
    [SerializeField] private CashRegister register;
    [SerializeField] private Collider2D player;      // hırsızın görmekten korktuğu kişi (usta)
    [SerializeField] private Transform door;         // arka kapının İÇ tarafı
    [SerializeField] private int minMoney = 100;     // kasada bundan az para varsa gelmeye değmez

    [SerializeField] private Upgrade lockUpgrade;    // "Kasa Kilidi" güçlendirmesi: çalınan para azalır

    private Thief current; // şu an dükkandaki hırsız (yoksa null)
    private float timer;

    // (mesaj, iyi haber mi?) Ekrandaki uyarı yazısı bunu dinler.
    public event Action<string, bool> Announced;

    public event Action Robbed;      // hırsız parayı aldı (ekran sallanır)
    public event Action ThiefHit;     // usta hırsıza vurdu
    public event Action ThiefFainted; // hırsız bayıldı

    public bool HasThief => current != null;

    // Hırsız bunları buradan okur.
    public AStarPathfinder Pathfinder => pathfinder;
    public Wallet Wallet => wallet;
    public CashRegister Register => register;
    public Collider2D PlayerCollider => player;
    public float StealMultiplier => lockUpgrade.Multiplier;
    public Vector3 DoorPoint => door.position;
    public Vector3 OutsidePoint => transform.position;

    private void Start()
    {
        timer = game.Day.ThiefInterval;
        if (timer <= 0f) enabled = false; // 0 = bu gün hırsız yok
    }

    private void Update()
    {
        if (game.State != GameStateManager.GameState.Playing) return; // kapanışta yeni hırsız gelmez
        if (current != null) return; // içeride zaten bir hırsız var

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        if (wallet.Money < minMoney) return; // kasa dolana kadar kapıda bekler

        timer = game.Day.ThiefInterval;

        List<Vector3> path = pathfinder.FindPath(OutsidePoint, register.StandPoint);
        if (path == null) return; // arka salon kapalıysa kasaya yol yoktur, hırsız gelemez

        current = Instantiate(thiefPrefab, OutsidePoint, Quaternion.identity);
        current.name = "Hirsiz";
        current.Setup(this, path);
        Debug.Log("Arka kapıdan bir hırsız girdi.");
    }

    public void ReportRobbed() { Robbed?.Invoke(); }
    public void ReportHit() { ThiefHit?.Invoke(); }
    public void ReportFainted() { ThiefFainted?.Invoke(); }

    public void Announce(string message, bool goodNews)
    {
        Debug.Log("Hırsız: " + message);
        Announced?.Invoke(message, goodNews);
    }

    // Scene'de kapının dışını (kırmızı) ve içini (turuncu) göster.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(0.6f, 0.6f, 0f));
        if (door == null) return;
        Gizmos.color = new Color(1f, 0.6f, 0f);
        Gizmos.DrawWireCube(door.position, new Vector3(0.6f, 0.6f, 0f));
    }
}
