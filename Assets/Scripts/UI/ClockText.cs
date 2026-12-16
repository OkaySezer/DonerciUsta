using TMPro;
using UnityEngine;

// Ekrandaki dükkan saati ("18:40"). Her karede değil, saat değişince (event) güncellenir.
public class ClockText : MonoBehaviour
{
    [SerializeField] private GameStateManager game;

    private TMP_Text label;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void OnEnable()  { game.ClockChanged += Show; }
    private void OnDisable() { game.ClockChanged -= Show; }

    private void Show(int hour, int minute)
    {
        label.text = $"{hour:00}:{minute:00}";
    }
}
