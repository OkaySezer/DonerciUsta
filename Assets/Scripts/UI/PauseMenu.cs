using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Duraklatma ekranı. ESC'ye (ya da gamepad'de Start'a) basınca açılır, bir daha basınca kapanır.
// Zamanı kendisi durdurmaz; oyun yöneticisine söyler, o da durumu değiştirip herkese haber verir.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField] private InputActionReference pauseAction; // ESC / Start
    [SerializeField] private GameObject panel;                 // açılıp kapanan kısım
    [SerializeField] private RectTransform box;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private GameObject selectedBefore; // duraklatmadan önce seçili düğme (ör. "Günü Bitir")

    private void Awake()
    {
        panel.SetActive(false);
        resumeButton.onClick.AddListener(game.TogglePause);
        restartButton.onClick.AddListener(game.Restart);
        menuButton.onClick.AddListener(GameScenes.LoadMenu);
    }

    private void OnEnable()
    {
        game.StateChanged += OnStateChanged;
        pauseAction.action.performed += OnPausePressed;
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        game.StateChanged -= OnStateChanged;
        pauseAction.action.performed -= OnPausePressed;
        pauseAction.action.Disable();
    }

    private void OnPausePressed(InputAction.CallbackContext context) { game.TogglePause(); }

    private void OnStateChanged(GameStateManager.GameState state)
    {
        bool paused = state == GameStateManager.GameState.Paused;
        if (paused == panel.activeSelf) return; // bizi ilgilendiren bir değişiklik yok

        if (paused)
        {
            selectedBefore = EventSystem.current.currentSelectedGameObject;
            panel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
            StartCoroutine(UiAnim.Run(0.25f, t => box.localScale = Vector3.one * Mathf.LerpUnclamped(0.8f, 1f, UiAnim.Bounce(t))));
        }
        else
        {
            panel.SetActive(false);
            EventSystem.current.SetSelectedGameObject(selectedBefore);
        }
    }
}
