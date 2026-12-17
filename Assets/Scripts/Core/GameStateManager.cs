using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyunun "hakemi": oyun şu an hangi durumda, ne zaman biter, kim kazandı?
// Durumlar arası geçişleri SADECE bu script yapar; diğerleri (HUD, sonuç paneli) StateChanged'i dinler.
//
//   Playing ──saat bitti, hedef tuttu──────▶ DayComplete  (kazandın)
//   Playing ──saat bitti, hedef tutmadı────▶ DayFailed    (günü tekrar oyna)
//   Playing ──yıldızlar bitti──────────────▶ GameOver     (dükkan kapandı)
public class GameStateManager : MonoBehaviour
{
    public enum GameState { Playing, Paused, DayComplete, DayFailed, GameOver }

    [SerializeField] private DayConfig[] days;     // bütün günlerin kartları, sırayla (Gün 1, Gün 2...)
    [SerializeField, Min(1)] private int startDay = 1; // oyun kaçıncı günden başlasın (test için değiştir)
    [SerializeField] private Wallet wallet;        // kasa
    [SerializeField] private Reputation reputation; // yıldızlar

    public GameState State { get; private set; }

    // static: sahne yeniden yüklenince SİLİNMEZ, böylece kaçıncı günde olduğumuzu unutmayız.
    // 0 = henüz gün seçilmedi, startDay'den başla.
    private static int currentDay;

    public int DayNumber => Mathf.Clamp(currentDay > 0 ? currentDay : startDay, 1, days.Length);
    public DayConfig Day => days[DayNumber - 1];    // bugünün ayarları (listeler 0'dan sayar)
    public bool HasNextDay => DayNumber < days.Length;
    public float TimeLeft { get; private set; }    // günün bitmesine kaç saniye var

    public event Action<GameState> StateChanged;
    public event Action<int, int> ClockChanged;     // (saat, dakika) ekrandaki saat değişince

    private int lastShownMinute = -1;

    // Play'e her basışta günü sıfırla (static değerler Editor'de kendiliğinden sıfırlanmıyor).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDay() { currentDay = 0; }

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

        if (TimeLeft <= 0f) EndDay();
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

    private void EndDay()
    {
        TimeLeft = 0f;
        SetState(wallet.Money >= Day.MoneyGoal ? GameState.DayComplete : GameState.DayFailed);
    }

    private void OnStarsChanged(int stars)
    {
        if (stars <= 0 && State == GameState.Playing) SetState(GameState.GameOver);
    }

    private void SetState(GameState newState)
    {
        State = newState;
        Time.timeScale = newState == GameState.Playing ? 1f : 0f; // oyun dışı durumlarda her şey donar
        Debug.Log("Oyun durumu: " + newState);
        StateChanged?.Invoke(newState);
    }

    // Aynı günü baştan başlat.
    public void Restart() { LoadDay(DayNumber); }

    // Sıradaki güne geç.
    public void NextDay() { LoadDay(DayNumber + 1); }

    // Oyuna ilk günden başla.
    public void RestartFromFirstDay() { LoadDay(1); }

    // Günü hatırla ve sahneyi yeniden yükle: dükkan o güne göre baştan kurulur.
    private void LoadDay(int dayNumber)
    {
        currentDay = dayNumber;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
