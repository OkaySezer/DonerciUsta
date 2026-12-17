using System;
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
    [SerializeField] private TMP_Text buttonLabel;   // düğmenin yazısı (duruma göre değişir)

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
                    Show("Gün bitti!", $"Hedef tuttu: {wallet.Money} / {goal}\nTebrikler usta!", "Sonraki Gün", game.NextDay);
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

    private void Show(string titleText, string messageText, string buttonText, Action buttonAction)
    {
        title.text = titleText;
        message.text = messageText;
        buttonLabel.text = buttonText;
        onButton = buttonAction;
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(retryButton.gameObject); // klavye/gamepad ile basılabilsin
    }
}
