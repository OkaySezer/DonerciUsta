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

    [SerializeField] private DayConfig day;        // bugünün ayarları
    [SerializeField] private Wallet wallet;        // kasa
    [SerializeField] private Reputation reputation; // yıldızlar

    public GameState State { get; private set; }
    public DayConfig Day => day;
    public float TimeLeft { get; private set; }    // günün bitmesine kaç saniye var

    public event Action<GameState> StateChanged;
    public event Action<int, int> ClockChanged;     // (saat, dakika) ekrandaki saat değişince

    private int lastShownMinute = -1;

    private void Start()
    {
        TimeLeft = day.Duration;
        reputation.Changed += OnStarsChanged;
        reputation.ResetStars(day.StartStars);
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
        float progress = 1f - Mathf.Clamp01(TimeLeft / day.Duration);       // gün ne kadar geçti (0-1)
        float hours = Mathf.Lerp(day.OpenHour, day.CloseHour, progress);
        int totalMinutes = Mathf.FloorToInt(hours * 60f / 10f) * 10;       // 10 dakikalık adımlarla

        if (totalMinutes == lastShownMinute) return; // değişmediyse haber verme
        lastShownMinute = totalMinutes;
        ClockChanged?.Invoke(totalMinutes / 60, totalMinutes % 60);
    }

    private void EndDay()
    {
        TimeLeft = 0f;
        SetState(wallet.Money >= day.MoneyGoal ? GameState.DayComplete : GameState.DayFailed);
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

    // Aynı günü baştan başlat (sahneyi yeniden yükle).
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
