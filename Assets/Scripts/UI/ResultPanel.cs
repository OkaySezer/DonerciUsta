using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Gün sonu ekranı: oyun bitince (kazandın / hedef tutmadı / yıldızlar bitti) açılır.
// Oyun yöneticisinin StateChanged olayını dinler; ne zaman açılacağına kendisi karar vermez.
// Gün kazanıldıysa altında günün hesabı (kazanç, giderler, kumbaraya kalan) satır satır belirir.
public class ResultPanel : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField] private Wallet wallet;
    [SerializeField] private ShopPanel shop;         // güçlendirme dükkanı (gün kazanılınca açılır)
    [SerializeField] private GameObject panel;       // açılıp kapanan kısım
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button retryButton;
    [SerializeField] private TMP_Text buttonLabel;   // düğmenin yazısı (duruma göre değişir)

    [Header("Günün hesabı")]
    [SerializeField] private RectTransform box;      // krem rengi pencere (hesap varken uzar)
    [SerializeField] private float shortHeight = 420f;
    [SerializeField] private float tallHeight = 730f;
    [SerializeField] private GameObject reportGroup;
    [SerializeField] private TMP_Text reportNames;   // sol sütun: "Dükkan kirası"
    [SerializeField] private TMP_Text reportValues;  // sağ sütun: "-100"
    [SerializeField] private TMP_Text netLabel;      // kumbaraya giren para

    private Action onButton; // düğmeye basılınca ne yapılacak (duruma göre değişir)

    private void Awake()
    {
        panel.SetActive(false);
        retryButton.onClick.AddListener(() => onButton?.Invoke());
    }

    private void OnEnable()  { game.StateChanged += OnStateChanged; }
    private void OnDisable() { game.StateChanged -= OnStateChanged; }

    private void OnStateChanged(GameStateManager.GameState state)
    {
        int goal = game.Day.MoneyGoal;
        switch (state)
        {
            case GameStateManager.GameState.DayComplete:
                if (game.HasNextDay)
                    Show("Gün bitti!", $"Hedef tuttu: {wallet.Money} / {goal}", "Dükkana Git", OpenShop, game.Report);
                else
                    Show("Kazandın!", $"Hedef tuttu: {wallet.Money} / {goal}\nBütün günleri bitirdin usta!", "Baştan Oyna", game.RestartFromFirstDay);
                break;
            case GameStateManager.GameState.DayFailed:
                Show("Hedef tutmadı", $"Kazanç: {wallet.Money} / {goal}\nGünü tekrar dene.", "Tekrar Oyna", game.Restart);
                break;
            case GameStateManager.GameState.GameOver:
                Show("Dükkan kapandı!", "Çok müşteri sinirlenip gitti,\nitibarın kalmadı.", "Tekrar Oyna", game.Restart);
                break;
        }
    }

    private void OpenShop()
    {
        panel.SetActive(false); // bu ekran kapanır, dükkan açılır
        shop.Open();
    }

    // report verilmezse hesap kısmı gizli kalır, pencere kısa olur.
    private void Show(string titleText, string messageText, string buttonText, Action buttonAction, DayReport report = null)
    {
        title.text = titleText;
        message.text = messageText;
        buttonLabel.text = buttonText;
        onButton = buttonAction;

        reportGroup.SetActive(report != null);
        box.sizeDelta = new Vector2(box.sizeDelta.x, report != null ? tallHeight : shortHeight);
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(retryButton.gameObject); // klavye/gamepad ile basılabilsin

        StartCoroutine(UiAnim.Run(0.35f, t => box.localScale = Vector3.one * Mathf.LerpUnclamped(0.7f, 1f, UiAnim.Bounce(t))));
        if (report != null) StartCoroutine(ShowReport(report));
    }

    private IEnumerator ShowReport(DayReport report)
    {
        StringBuilder names = new StringBuilder("Bugünkü kazanç\nMalzeme\nDükkan kirası\nGarson maaşı");
        StringBuilder values = new StringBuilder($"+{report.Earned}\n-{report.Ingredients}\n-{report.Rent}\n-{report.Wage}");
        int lines = 4;
        if (report.CleanBonus > 0)
        {
            names.Append("\nTemiz kapanış");
            values.Append("\n+" + report.CleanBonus);
            lines++;
        }
        reportNames.text = names.ToString();
        reportValues.text = values.ToString();
        netLabel.text = "";

        // Satırlar tek tek belirsin, en sonda kalan para sayarak artsın.
        for (int visible = 0; visible <= lines; visible++)
        {
            reportNames.maxVisibleLines = reportValues.maxVisibleLines = visible;
            yield return new WaitForSecondsRealtime(0.28f);
        }
        yield return UiAnim.Run(0.6f, t => netLabel.text = "Kumbaraya: " + Mathf.RoundToInt(report.Net * UiAnim.EaseOut(t)));
    }
}
