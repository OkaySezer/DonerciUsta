using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Saat 22:00 olunca ekranın altında çıkan kapanış paneli.
// Kaç müşteri ve kaç kirli tabak kaldığını gösterir. Müşteri kalmayınca "Günü Bitir" açılır.
// Sayıları her karede saymaz; müşteri gidince ve tabak temizlenince haber alır.
public class ClosingPanel : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField] private CustomerSpawner customers;
    [SerializeField] private SeatManager seats;
    [SerializeField] private RectTransform panel;     // açılıp kapanan kısım
    [SerializeField] private TMP_Text customerLabel;
    [SerializeField] private TMP_Text dirtyLabel;
    [SerializeField] private Button finishButton;
    [SerializeField] private Color waitingColor = new Color(1f, 0.82f, 0.2f);  // daha iş var
    [SerializeField] private Color doneColor = new Color(0.55f, 0.90f, 0.45f); // tamam

    private void Awake()
    {
        panel.gameObject.SetActive(false);
        finishButton.onClick.AddListener(game.FinishDay);
    }

    private void OnEnable()
    {
        game.StateChanged += OnStateChanged;
        customers.InsideChanged += Refresh;
        customers.TipsChanged += Refresh;
        seats.DirtyChanged += Refresh;
    }

    private void OnDisable()
    {
        game.StateChanged -= OnStateChanged;
        customers.InsideChanged -= Refresh;
        customers.TipsChanged -= Refresh;
        seats.DirtyChanged -= Refresh;
    }

    private void OnStateChanged(GameStateManager.GameState state)
    {
        if (state == GameStateManager.GameState.Paused) return; // duraklatma paneli değiştirmez

        bool closing = state == GameStateManager.GameState.Closing;
        bool alreadyOpen = panel.gameObject.activeSelf;
        panel.gameObject.SetActive(closing);
        if (!closing || alreadyOpen) return; // duraklatmadan döndüyse yeniden zıplamasın

        Refresh();
        // Alttan yukarı zıplayarak gelsin.
        Vector2 place = panel.anchoredPosition;
        StartCoroutine(UiAnim.Run(0.45f, t => panel.anchoredPosition = place + Vector2.down * (220f * (1f - UiAnim.Bounce(t)))));
    }

    private void Refresh()
    {
        if (!panel.gameObject.activeSelf) return;

        int waiting = customers.InsideCount;
        int tips = customers.LooseTips;
        if (waiting > 0) customerLabel.text = $"İçeride {waiting} müşteri var, servise devam!";
        else if (tips > 0) customerLabel.text = $"Masalarda {tips} bahşiş kaldı, topla!"; // toplanmayan bahşiş yanar
        else customerLabel.text = "Bütün müşteriler gitti.";
        customerLabel.color = waiting > 0 || tips > 0 ? waitingColor : doneColor;

        int dirty = seats.DirtyCount;
        dirtyLabel.text = dirty > 0
            ? $"{dirty} kirli tabak kaldı (hepsini topla: +{game.Day.CleanBonus})"
            : $"Her yer tertemiz! (+{game.Day.CleanBonus})";
        dirtyLabel.color = dirty > 0 ? waitingColor : doneColor;

        bool canFinish = waiting == 0;
        if (canFinish && !finishButton.interactable) EventSystem.current.SetSelectedGameObject(finishButton.gameObject);
        finishButton.interactable = canFinish;
    }
}
