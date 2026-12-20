using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random; // System'in de Random'ı var, Unity'ninkini kullan

// Gün sonundaki güçlendirme dükkanı.
//
//   Kutu ──parayı ver──▶ 3 rastgele kart ──birini seç──▶ güçlendirme senin ──▶ Kutu (bugünlük daha pahalı)
//
// Yeni güçlendirme eklemek = "upgrades" listesine yeni bir bilgi kartı koymak.
public class ShopPanel : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField] private Upgrade[] upgrades;       // kutudan çıkabilecek her şey

    [Header("Kutu")]
    [SerializeField] private int basePrice = 100;      // ilk kutunun fiyatı
    [SerializeField] private int priceStepToday = 60;  // bugün açılan her kutu sıradakini bu kadar pahalılaştırır (yarın sıfırlanır)
    [SerializeField] private int priceStepTotal = 5;   // alınan her güçlendirme fiyatı kalıcı olarak bu kadar artırır
    [SerializeField] private int choiceCount = 3;      // kutudan kaç seçenek çıkar

    [Header("Ekran")]
    [SerializeField] private GameObject panel;         // açılıp kapanan kısım
    [SerializeField] private RectTransform box;        // krem rengi pencere
    [SerializeField] private TMP_Text savingsLabel;    // biriken para
    [SerializeField] private TMP_Text hintLabel;       // "Birini seç!"
    [SerializeField] private GameObject packageGroup;  // kutu resmi + düğmesi
    [SerializeField] private RectTransform packageIcon;
    [SerializeField] private Button buyButton;
    [SerializeField] private TMP_Text priceLabel;
    [SerializeField] private GameObject priceCoin;     // fiyatın yanındaki coin
    [SerializeField] private float coinSpace = 64f;    // yazının solunda coin için bırakılan yer
    [SerializeField] private Button nextDayButton;

    [Header("Kartlar")]
    [SerializeField] private UpgradeCard cardPrefab;
    [SerializeField] private Transform cardParent;
    [SerializeField] private float cardSpacing = 420f;
    [SerializeField] private OwnedUpgrade ownedPrefab; // alttaki küçük kutucuk
    [SerializeField] private Transform ownedParent;
    [SerializeField] private StarBurst stars;

    private readonly List<UpgradeCard> cards = new List<UpgradeCard>();   // şu an masadaki seçenekler
    private readonly List<OwnedUpgrade> owned = new List<OwnedUpgrade>();

    private int openedToday; // bugün açılan kutu (sahne her gün yeniden yüklendiği için kendiliğinden sıfırlanır)

    private int Price => basePrice + priceStepToday * openedToday + priceStepTotal * PlayerProgress.TotalLevels;

    public event Action BoxOpened;    // kutuya para verildi, açılıyor
    public event Action UpgradeTaken; // bir kart seçildi

    private void Awake()
    {
        panel.SetActive(false);
        buyButton.onClick.AddListener(BuyPackage);
        nextDayButton.onClick.AddListener(game.NextDay);
    }

    // Sonuç ekranındaki "Dükkana Git" düğmesi çağırır.
    public void Open()
    {
        panel.SetActive(true);
        foreach (Upgrade upgrade in upgrades)
        {
            OwnedUpgrade chip = Instantiate(ownedPrefab, ownedParent);
            chip.Show(upgrade);
            owned.Add(chip);
        }
        savingsLabel.text = PlayerProgress.Savings.ToString();
        ShowPackage();
        StartCoroutine(UiAnim.Run(0.35f, t => box.localScale = Vector3.one * Mathf.LerpUnclamped(0.7f, 1f, UiAnim.Bounce(t))));
    }

    private void Update()
    {
        // Kutu beklerken hafifçe sallansın, "beni aç" desin.
        if (packageGroup.activeInHierarchy && buyButton.interactable)
            packageIcon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 3f) * 5f);
    }

    // ---------- 1) Kutu ----------

    private void ShowPackage()
    {
        bool anythingLeft = upgrades.Any(u => !u.IsMaxed);
        bool canBuy = anythingLeft && PlayerProgress.Savings >= Price;

        packageGroup.SetActive(true);
        packageIcon.localScale = Vector3.one;
        packageIcon.localRotation = Quaternion.identity;
        priceLabel.text = anythingLeft ? Price.ToString() : "Tamam";
        priceLabel.rectTransform.offsetMin = new Vector2(anythingLeft ? coinSpace : 0f, 0f); // coin yoksa yazı ortada dursun
        priceCoin.SetActive(anythingLeft);
        buyButton.interactable = canBuy;
        nextDayButton.interactable = true;

        if (!anythingLeft) hintLabel.text = "Bütün güçlendirmeleri aldın usta!";
        else if (canBuy) hintLabel.text = $"Kutuyu aç, {choiceCount} seçenekten birini al!";
        else hintLabel.text = "Paran yetmiyor. Kutular yarın yine ucuzlayacak!";

        Select(canBuy ? buyButton : nextDayButton);
    }

    private void BuyPackage()
    {
        int before = PlayerProgress.Savings;
        if (!PlayerProgress.TrySpend(Price)) return;

        openedToday++;
        BoxOpened?.Invoke();
        // Animasyon bitene kadar hiçbir düğmeye basılamasın.
        buyButton.interactable = false;
        nextDayButton.interactable = false;
        StartCoroutine(OpenPackage(before));
    }

    private IEnumerator OpenPackage(int moneyBefore)
    {
        // Para sayarak azalır, kutu gittikçe daha hızlı titrer.
        yield return UiAnim.Run(0.7f, t =>
        {
            savingsLabel.text = Mathf.RoundToInt(Mathf.Lerp(moneyBefore, PlayerProgress.Savings, UiAnim.EaseOut(t))).ToString();
            packageIcon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * t * 60f) * 14f * t);
            packageIcon.localScale = Vector3.one * (1f + 0.25f * t);
        });

        Vector3 from = cardParent.InverseTransformPoint(packageIcon.position);
        stars.Play(packageIcon.position);
        packageGroup.SetActive(false);
        hintLabel.text = "";
        yield return DealCards(from);
    }

    // ---------- 2) Kartlar ----------

    private IEnumerator DealCards(Vector3 from)
    {
        List<Upgrade> choices = PickRandom(choiceCount);
        for (int i = 0; i < choices.Count; i++)
        {
            UpgradeCard card = Instantiate(cardPrefab, cardParent);
            card.Setup(choices[i], Choose);
            cards.Add(card);
            Vector3 place = new Vector3((i - (choices.Count - 1) / 2f) * cardSpacing, 0f, 0f); // ortaya göre yan yana
            StartCoroutine(card.FlyIn(from, place));
        }
        yield return new WaitForSecondsRealtime(0.55f);

        // Kartlar soldan sağa tek tek açılır.
        foreach (UpgradeCard card in cards) yield return card.Flip();

        hintLabel.text = "Birini seç!";
        foreach (UpgradeCard card in cards) card.SetChoosable(true);
        Select(cards[cards.Count / 2].GetComponent<Button>());
    }

    // Seviyesi dolmamış güçlendirmeleri karıştır, baştan istenen kadarını al (aynı kart iki kere çıkmaz).
    private List<Upgrade> PickRandom(int count)
    {
        List<Upgrade> pool = upgrades.Where(u => !u.IsMaxed).ToList();
        for (int i = 0; i < pool.Count; i++)
        {
            int other = Random.Range(i, pool.Count);
            (pool[i], pool[other]) = (pool[other], pool[i]); // yer değiştir
        }
        return pool.Take(count).ToList();
    }

    // ---------- 3) Seçim ----------

    private void Choose(UpgradeCard chosen)
    {
        foreach (UpgradeCard card in cards) card.SetChoosable(false);
        PlayerProgress.AddLevel(chosen.Upgrade);
        UpgradeTaken?.Invoke();
        game.SaveProgress(); // alınan güçlendirme kayda geçsin
        StartCoroutine(TakeCard(chosen));
    }

    private IEnumerator TakeCard(UpgradeCard chosen)
    {
        hintLabel.text = chosen.Upgrade.DisplayName + " senin!";
        chosen.transform.SetAsLastSibling(); // diğerlerinin önünden uçsun
        stars.Play(chosen.transform.position);
        foreach (UpgradeCard card in cards)
            if (card != chosen) StartCoroutine(card.Vanish());

        OwnedUpgrade chip = owned.Find(o => o.Upgrade == chosen.Upgrade);
        yield return chosen.FlyTo(chip.transform.position);

        foreach (UpgradeCard card in cards) Destroy(card.gameObject);
        cards.Clear();
        yield return chip.Pop();
        ShowPackage();
    }

    private static void Select(Button button)
    {
        EventSystem.current.SetSelectedGameObject(button.gameObject); // klavye/gamepad ile kullanılabilsin
    }
}
