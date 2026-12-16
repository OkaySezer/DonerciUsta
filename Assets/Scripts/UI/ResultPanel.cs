using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Gün sonu ekranı: oyun bitince (kazandın / hedef tutmadı / yıldızlar bitti) açılır.
// Oyun yöneticisinin StateChanged olayını dinler; ne zaman açılacağına kendisi karar vermez.
public class ResultPanel : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField] private Wallet wallet;
    [SerializeField] private GameObject panel;       // açılıp kapanan kısım
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button retryButton;

    private void Awake()
    {
        panel.SetActive(false);
        retryButton.onClick.AddListener(game.Restart);
    }

    private void OnEnable()  { game.StateChanged += OnStateChanged; }
    private void OnDisable() { game.StateChanged -= OnStateChanged; }

    private void OnStateChanged(GameStateManager.GameState state)
    {
        int goal = game.Day.MoneyGoal;
        switch (state)
        {
            case GameStateManager.GameState.DayComplete:
                Show("Gün bitti!", $"Hedef tuttu: {wallet.Money} / {goal}\nTebrikler usta!");
                break;
            case GameStateManager.GameState.DayFailed:
                Show("Hedef tutmadı", $"Kazanç: {wallet.Money} / {goal}\nGünü tekrar dene.");
                break;
            case GameStateManager.GameState.GameOver:
                Show("Dükkan kapandı!", "Çok müşteri sinirlenip gitti,\nitibarın kalmadı.");
                break;
        }
    }

    private void Show(string titleText, string messageText)
    {
        title.text = titleText;
        message.text = messageText;
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(retryButton.gameObject); // klavye/gamepad ile basılabilsin
    }
}
