using System;
using UnityEngine;

// Oyunun "hakemi": oyun şu an hangi durumda, ne zaman biter, kim kazandı?
// Durumlar arası geçişleri SADECE bu script yapar; diğerleri (HUD, sonuç paneli) StateChanged'i dinler.
//
//   Playing ──saat 22:00 oldu──▶ Closing   (yeni müşteri gelmez, kalanlara servis yapılır, etraf toplanır)
//   Closing ──"Günü Bitir", hedef tuttu────▶ DayComplete  (kazandın)
//   Closing ──"Günü Bitir", hedef tutmadı──▶ DayFailed    (günü tekrar oyna)
//   Playing ya da Closing ──yıldızlar bitti──▶ GameOver   (dükkan kapandı)
//   Playing ya da Closing ◀──ESC──▶ Paused   (durunca nereden geldiysek oraya döneriz)
public class GameStateManager : MonoBehaviour
{
    public enum GameState { Playing, Closing, Paused, DayComplete, DayFailed, GameOver }

    [SerializeField] private DayConfig[] days;     // bütün günlerin kartları, sırayla (Gün 1, Gün 2...)
    [SerializeField, Min(1)] private int startDay = 1; // oyun kaçıncı günden başlasın (test için değiştir)
    [SerializeField] private Wallet wallet;        // kasa
    [SerializeField] private Reputation reputation; // yıldızlar
    [SerializeField] private CustomerSpawner customers; // içeride müşteri kaldı mı?
    [SerializeField] private SeatManager seats;         // kirli tabak kaldı mı?

    public GameState State { get; private set; }

    // static: sahne yeniden yüklenince SİLİNMEZ, böylece kaçıncı günde olduğumuzu unutmayız.
    // 0 = henüz gün seçilmedi, startDay'den başla.
    private static int currentDay;

    public int DayNumber => Mathf.Clamp(currentDay > 0 ? currentDay : startDay, 1, days.Length);
    public DayConfig Day => days[DayNumber - 1];    // bugünün ayarları (listeler 0'dan sayar)
    public bool HasNextDay => DayNumber < days.Length;
    public DayReport Report { get; private set; }  // gün sonu hesabı (gün bitince dolar)
    public bool IsOver => State == GameState.DayComplete || State == GameState.DayFailed || State == GameState.GameOver;
    public bool IsRunning => State == GameState.Playing || State == GameState.Closing; // zaman akıyor mu?
    public float TimeLeft { get; private set; }    // günün bitmesine kaç saniye var

    public event Action<GameState> StateChanged;
    public event Action<int, int> ClockChanged;     // (saat, dakika) ekrandaki saat değişince

    private int lastShownMinute = -1;
    private GameState stateBeforePause;

    // Play'e her basışta günü sıfırla (static değerler Editor'de kendiliğinden sıfırlanmıyor).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDay() { currentDay = 0; }

    // Ana menü çağırır: dükkan sahnesini istenen günden başlat.
    public static void StartFromDay(int dayNumber)
    {
        currentDay = dayNumber;
        GameScenes.LoadShop();
    }

    // Bu ekstra ilk kaçıncı gün geliyor? (Kapalı tezgahın tabelasında yazar. Hiç gelmiyorsa 0.)
    public int FirstDayWith(Ingredient extra)
    {
        for (int i = 0; i < days.Length; i++)
            if (days[i].HasExtra(extra)) return i + 1;
        return 0;
    }

    private void Start()
    {
        TimeLeft = Day.Duration;
        reputation.Changed += OnStarsChanged;
        reputation.ResetStars(Day.StartStars);
        SetState(GameState.Playing);
        UpdateClock();
    }

    private void OnDestroy()
    {
        reputation.Changed -= OnStarsChanged;
        Time.timeScale = 1f; // sahne kapanırken zamanı açık bırak
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        TimeLeft -= Time.deltaTime;
        UpdateClock();

        if (TimeLeft <= 0f) StartClosing();
    }

    // Gerçek saniyeyi dükkan saatine çevirir: 180 sn → 10:00'dan 22:00'ye.
    private void UpdateClock()
    {
        float progress = 1f - Mathf.Clamp01(TimeLeft / Day.Duration);       // gün ne kadar geçti (0-1)
        float hours = Mathf.Lerp(Day.OpenHour, Day.CloseHour, progress);
        int totalMinutes = Mathf.FloorToInt(hours * 60f / 10f) * 10;       // 10 dakikalık adımlarla

        if (totalMinutes == lastShownMinute) return; // değişmediyse haber verme
        lastShownMinute = totalMinutes;
        ClockChanged?.Invoke(totalMinutes / 60, totalMinutes % 60);
    }

    // Saat doldu: kapı kapanır ama oyun durmaz. Günü oyuncu "Günü Bitir" ile bitirir.
    private void StartClosing()
    {
        TimeLeft = 0f;
        SetState(GameState.Closing);
    }

    // "Günü Bitir" düğmesi çağırır. İçeride müşteri varken bitmez.
    public void FinishDay()
    {
        if (State != GameState.Closing || customers.InsideCount > 0) return;

        Report = new DayReport(Day, wallet.Money, seats.DirtyCount == 0);
        bool won = wallet.Money >= Day.MoneyGoal;
        if (won)
        {
            PlayerProgress.AddSavings(Report.Net); // giderlerden kalan kumbaraya (kaybedilen günün parası girmez)
            SaveProgress();
        }
        SetState(won ? GameState.DayComplete : GameState.DayFailed);
    }

    // Kazanılan günden sonraki günü kaydet. Son gün de kazanıldıysa devam edilecek gün kalmadı, kaydı sil.
    public void SaveProgress()
    {
        if (HasNextDay) PlayerProgress.Save(DayNumber + 1);
        else PlayerProgress.DeleteSave();
    }

    // ESC ya da "Devam" düğmesi: oyun açıksa durdur, durmuşsa kaldığı yerden sürdür.
    public void TogglePause()
    {
        if (State == GameState.Paused) SetState(stateBeforePause);
        else if (!IsOver)
        {
            stateBeforePause = State;
            SetState(GameState.Paused);
        }
    }

    private void OnStarsChanged(int stars)
    {
        if (stars <= 0 && !IsOver) SetState(GameState.GameOver);
    }

    private void SetState(GameState newState)
    {
        State = newState;
        Time.timeScale = IsRunning ? 1f : 0f; // oyun dışı durumlarda her şey donar
        Debug.Log("Oyun durumu: " + newState);
        StateChanged?.Invoke(newState);
    }

    // Aynı günü baştan başlat.
    public void Restart() { LoadDay(DayNumber); }

    // Sıradaki güne geç.
    public void NextDay() { LoadDay(DayNumber + 1); }

    // Oyuna ilk günden başla: para ve güçlendirmeler de sıfırlanır.
    public void RestartFromFirstDay()
    {
        PlayerProgress.Reset();
        LoadDay(1);
    }

    // Günü hatırla ve sahneyi yeniden yükle: dükkan o güne göre baştan kurulur.
    private void LoadDay(int dayNumber)
    {
        Time.timeScale = 1f;
        StartFromDay(dayNumber);
    }
}
