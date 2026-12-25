using UnityEngine;

// Dükkanda olanları dinler ve sesini çaldırır (GameFeel'in ses için olanı).
// Kasa, müşteri ya da hırsız kodu sesi bilmez; bütün bağlantı burada durur.
public class GameAudio : MonoBehaviour
{
    [SerializeField] private SoundPlayer player;
    [SerializeField] private MusicPlayer music;

    [Header("Dinlenenler")]
    [SerializeField] private GameStateManager game;
    [SerializeField] private CustomerSpawner customers;
    [SerializeField] private Wallet wallet;
    [SerializeField] private Reputation reputation;
    [SerializeField] private SeatManager seats;
    [SerializeField] private ThiefSpawner thieves;
    [SerializeField] private CatSpawner cats;
    [SerializeField] private CashRegister register;
    [SerializeField] private PlayerCarry carry;
    [SerializeField] private PlayerInteract interact;
    [SerializeField] private PlayerDash dash;
    [SerializeField] private ShopPanel shop;

    // "Arttı mı, azaldı mı?" diyebilmek için son bildiğimiz sayılar
    private int lastCustomers, lastMoney, lastStars, lastDirty, lastItems;
    private bool closingAnnounced;

    private void OnEnable()
    {
        game.StateChanged += OnStateChanged;
        customers.InsideChanged += OnCustomersChanged;
        customers.OrderOpened += OnOrderOpened;
        customers.OrderServed += OnOrderServed;
        customers.OrderRejected += OnOrderRejected;
        wallet.Changed += OnMoneyChanged;
        reputation.Changed += OnStarsChanged;
        seats.DirtyChanged += OnDirtyChanged;
        thieves.Robbed += OnRobbed;
        thieves.ThiefHit += OnThiefHit;
        thieves.ThiefFainted += OnThiefFainted;
        cats.Meowed += OnMeowed;
        cats.Shooed += OnShooed;
        cats.Called += OnCalled;
        register.AlarmChanged += OnAlarmChanged;
        carry.Changed += OnCarryChanged;
        interact.HoldChanged += OnHoldChanged;
        interact.Used += OnUsed;
        dash.Dashed += OnDashed;
        dash.Exhausted += OnExhausted;
        shop.BoxOpened += OnBoxOpened;
        shop.UpgradeTaken += OnUpgradeTaken;
    }

    private void OnDisable()
    {
        game.StateChanged -= OnStateChanged;
        customers.InsideChanged -= OnCustomersChanged;
        customers.OrderOpened -= OnOrderOpened;
        customers.OrderServed -= OnOrderServed;
        customers.OrderRejected -= OnOrderRejected;
        wallet.Changed -= OnMoneyChanged;
        reputation.Changed -= OnStarsChanged;
        seats.DirtyChanged -= OnDirtyChanged;
        thieves.Robbed -= OnRobbed;
        thieves.ThiefHit -= OnThiefHit;
        thieves.ThiefFainted -= OnThiefFainted;
        cats.Meowed -= OnMeowed;
        cats.Shooed -= OnShooed;
        cats.Called -= OnCalled;
        register.AlarmChanged -= OnAlarmChanged;
        carry.Changed -= OnCarryChanged;
        interact.HoldChanged -= OnHoldChanged;
        interact.Used -= OnUsed;
        dash.Dashed -= OnDashed;
        dash.Exhausted -= OnExhausted;
        shop.BoxOpened -= OnBoxOpened;
        shop.UpgradeTaken -= OnUpgradeTaken;
    }

    // ---------- Oyun durumu ----------

    private void OnStateChanged(GameStateManager.GameState state)
    {
        player.PauseLoops(!game.IsRunning);
        music.SetQuiet(!game.IsRunning); // duraklatınca ve gün sonunda müzik kısılır

        if (state == GameStateManager.GameState.DayComplete) player.Play(GameSound.Win);
        else if (game.IsOver) player.Play(GameSound.Lose);
        else if (state == GameStateManager.GameState.Closing && !closingAnnounced)
        {
            closingAnnounced = true; // kapanışta duraklatıp dönünce bir daha çalmasın
            player.Play(GameSound.Closing);
        }
    }

    // ---------- Müşteri, para, yıldız ----------

    private void OnCustomersChanged()
    {
        if (customers.InsideCount > lastCustomers) player.Play(GameSound.DoorBell);
        lastCustomers = customers.InsideCount;
    }

    private void OnOrderOpened(Customer customer) { player.Play(GameSound.OrderOpened); }
    private void OnOrderServed()                  { player.Play(GameSound.OrderServed); }
    private void OnOrderRejected()                { player.Play(GameSound.OrderWrong); }

    private void OnMoneyChanged(int money)
    {
        if (money > lastMoney) player.Play(GameSound.Money);
        lastMoney = money;
    }

    private void OnStarsChanged(int stars)
    {
        if (stars < lastStars) player.Play(GameSound.StarLost);
        lastStars = stars;
    }

    private void OnDirtyChanged()
    {
        int dirty = seats.DirtyCount;
        if (dirty < lastDirty) player.Play(GameSound.TableClean);
        lastDirty = dirty;
    }

    // ---------- Usta ----------

    private void OnCarryChanged()
    {
        if (carry.Items.Count > lastItems) player.Play(GameSound.PickUp);
        lastItems = carry.Items.Count;
    }

    // Basılı tutarken: masadaysa silme, tezgahtaysa kesme sesi
    private void OnHoldChanged(IInteractable thing)
    {
        player.SetLoop(GameSound.Wiping, thing is Table);
        player.SetLoop(GameSound.Cutting, thing is IngredientStation);
    }

    private void OnUsed(IInteractable thing)
    {
        if (thing is TrashBin) player.Play(GameSound.Trash);
    }

    private void OnDashed()    { player.Play(GameSound.Dash); }
    private void OnExhausted() { player.Play(GameSound.Tired); }

    // ---------- Hırsız ----------

    private void OnAlarmChanged(bool on) { player.SetLoop(GameSound.Alarm, on); }
    private void OnRobbed()              { player.Play(GameSound.Robbed); }
    private void OnThiefHit()            { player.Play(GameSound.Punch); }
    private void OnThiefFainted()        { player.Play(GameSound.ThiefFainted); }

    // ---------- Kedi ----------

    private void OnMeowed() { player.Play(GameSound.Meow); }
    private void OnShooed() { player.Play(GameSound.Shoo); }
    private void OnCalled() { player.Play(GameSound.CallCat); }

    // ---------- Güçlendirme dükkanı ----------

    private void OnBoxOpened()    { player.Play(GameSound.BoxOpened); }
    private void OnUpgradeTaken() { player.Play(GameSound.UpgradeTaken); }
}
