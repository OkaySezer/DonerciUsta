using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ana menü: Yeni Oyun, Devam Et, Çıkış.
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueLabel;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        continueButton.onClick.AddListener(ContinueGame);
        newGameButton.onClick.AddListener(NewGame);
        quitButton.onClick.AddListener(Quit);
    }

    private void Start()
    {
        int savedDay = PlayerProgress.SavedDay;
        bool hasSave = savedDay > 0;
        continueButton.interactable = hasSave; // kayıt yoksa düğme soluk
        continueLabel.text = hasSave ? $"Devam Et (Gün {savedDay})" : "Devam Et";
        EventSystem.current.SetSelectedGameObject((hasSave ? continueButton : newGameButton).gameObject);
    }

    private void ContinueGame()
    {
        GameStateManager.StartFromDay(PlayerProgress.Load());
    }

    // Eski kayıt hemen silinmez; yeni oyunda ilk gün kazanılınca üstüne yazılır.
    private void NewGame()
    {
        PlayerProgress.Reset();
        GameStateManager.StartFromDay(1);
    }

    private void Quit()
    {
        Debug.Log("Oyundan çıkıldı."); // Application.Quit Editor'de çalışmaz, sadece build'de kapatır
        Application.Quit();
    }
}
