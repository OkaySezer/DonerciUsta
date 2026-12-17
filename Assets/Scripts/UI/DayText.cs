using TMPro;
using UnityEngine;

// Ekrandaki gün yazısı ("Gün 2"). Gün sahne boyunca değişmediği için bir kere yazmak yeter.
public class DayText : MonoBehaviour
{
    [SerializeField] private GameStateManager game;

    private void Start()
    {
        GetComponent<TMP_Text>().text = game.Day.DisplayName;
    }
}
