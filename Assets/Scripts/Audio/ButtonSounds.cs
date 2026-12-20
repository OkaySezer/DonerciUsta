using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Menü düğmelerinin sesi: basınca "tık", klavye ya da gamepad ile gezinince hafif bir ses.
// Her düğmeye tek tek script koymak yerine sahnedeki bütün düğmeleri başta bir kez dinler.
public class ButtonSounds : MonoBehaviour
{
    [SerializeField] private SoundPlayer player;

    private GameObject lastSelected;

    private void Start()
    {
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            button.onClick.AddListener(PlayClick);
    }

    private void PlayClick() { player.Play(GameSound.Click); }

    private void Update()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected == lastSelected) return;

        // Panel ilk açılınca (önceden seçili düğme yokken ya da kapanmışken) ses çıkarma.
        if (selected != null && lastSelected != null && lastSelected.activeInHierarchy) player.Play(GameSound.Move);
        lastSelected = selected;
    }
}
