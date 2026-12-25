using System;
using UnityEngine;

// Gün kartında yazan aralıklarla dükkana kedi gönderir. Aynı anda en fazla bir kedi olur.
// Kedi müşterilerle aynı kapıdan girer ve ancak siparişini bekleyen biri varsa gelir.
public class CatSpawner : MonoBehaviour
{
    [SerializeField] private Cat catPrefab;
    [SerializeField] private GameStateManager game;
    [SerializeField] private AStarPathfinder pathfinder;
    [SerializeField] private CustomerSpawner customers;
    [SerializeField] private ThiefSpawner thieves; // hırsız varken kedi gelmesin, ikisi birden fazla olur

    private float timer;

    public Cat Current { get; private set; } // şu an dükkandaki kedi (yoksa null)

    public event Action<string, bool> Announced; // ekrandaki uyarı yazısı dinler
    public event Action Meowed;                  // ses için
    public event Action Shooed;

    // Kedi bunları buradan okur.
    public AStarPathfinder Pathfinder => pathfinder;
    public CustomerSpawner Customers => customers;

    private void Start()
    {
        timer = game.Day.CatInterval;
        if (timer <= 0f) enabled = false; // 0 = bu gün kedi yok
    }

    private void Update()
    {
        if (game.State != GameStateManager.GameState.Playing) return; // kapanışta yeni kedi gelmez
        if (Current != null) return; // içeride zaten bir kedi var

        timer -= Time.deltaTime;
        if (timer > 0f || thieves.HasThief) return;

        Table table = customers.FindWaitingTable(null);
        if (table == null) return; // kızdıracak kimse yok, kapıda bekler

        timer = game.Day.CatInterval;
        Current = Instantiate(catPrefab, customers.OutsidePoint, Quaternion.identity);
        Current.name = "Kedi";
        Current.Setup(this, table);
    }

    public void ReportAnnoying() { Announced?.Invoke("Kedi müşterileri kızdırıyor, kovala!", false); }
    public void ReportMeow()     { Meowed?.Invoke(); }
    public void ReportShooed()   { Shooed?.Invoke(); }
}
