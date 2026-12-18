using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// İlk gün ekranın altında tuşları sırayla öğretir. Oyuncu o tuşu kullanınca sıradaki ipucuna geçer.
// Gamepad kullanılıyorsa gamepad'in tuşunu yazar.
public class ControlHints : MonoBehaviour
{
    [Serializable]
    private class Hint
    {
        public InputActionReference action; // bu tuş kullanılınca ipucu biter
        public string keyboardKey;          // "WASD"
        public string gamepadKey;           // "Sol çubuk"
        public string text;                 // "Yürü"
    }

    [SerializeField] private GameStateManager game;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text keyLabel;
    [SerializeField] private TMP_Text textLabel;
    [SerializeField] private Hint[] hints;
    [SerializeField] private float minShowTime = 2.5f; // tuşa hemen bassa bile okuyacak kadar kalsın

    private int current;
    private float shownFor;
    private bool used;

    private void Start()
    {
        if (game.DayNumber > 1) { panel.SetActive(false); enabled = false; return; } // sadece ilk gün
        ShowHint();
    }

    private void Update()
    {
        bool playing = game.State == GameStateManager.GameState.Playing;
        panel.SetActive(playing); // kapanış ve duraklatma panelleriyle çakışmasın
        if (!playing) return;

        ShowKeyName();
        shownFor += Time.deltaTime;
        if (hints[current].action.action.IsPressed()) used = true;

        if (used && shownFor >= minShowTime)
        {
            current++;
            if (current < hints.Length) ShowHint();
            else { panel.SetActive(false); enabled = false; } // hepsi öğrenildi
        }
    }

    private void ShowHint()
    {
        shownFor = 0f;
        used = false;
        textLabel.text = hints[current].text;
        ShowKeyName();
    }

    private void ShowKeyName()
    {
        // En son hangisine dokunulduysa onun tuşunu göster.
        bool gamepad = Gamepad.current != null &&
                       (Keyboard.current == null || Gamepad.current.lastUpdateTime > Keyboard.current.lastUpdateTime);
        keyLabel.text = gamepad ? hints[current].gamepadKey : hints[current].keyboardKey;
    }
}
