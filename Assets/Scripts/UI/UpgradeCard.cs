using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Kutudan çıkan güçlendirme kartı. Önce arkası dönük gelir, sonra çevrilir ve seçilebilir olur.
public class UpgradeCard : MonoBehaviour, IPointerEnterHandler
{
    [Header("Yüzler")]
    [SerializeField] private GameObject front;
    [SerializeField] private GameObject back;       // soru işaretli arka yüz
    [SerializeField] private GameObject highlight;  // seçiliyken görünen turuncu çerçeve

    [Header("Ön yüz")]
    [SerializeField] private Image groupPanel;      // üstteki renkli şerit
    [SerializeField] private TMP_Text groupLabel;   // "Garson"
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private TMP_Text descriptionLabel;
    [SerializeField] private TMP_Text effectLabel;  // "Hız +%8"
    [SerializeField] private Image[] levelDots;
    [SerializeField] private Color dotOn = new Color(0.35f, 0.75f, 0.30f);   // zaten alınmış
    [SerializeField] private Color dotNext = new Color(1f, 0.66f, 0.26f);    // bu kartla gelecek
    [SerializeField] private Color dotOff = new Color(0.85f, 0.79f, 0.69f);

    [Header("Seçim")]
    [SerializeField] private Button button;
    [SerializeField] private float selectedScale = 1.07f;

    private bool choosable;

    public Upgrade Upgrade { get; private set; }
    private bool IsSelected => EventSystem.current.currentSelectedGameObject == gameObject;

    public void Setup(Upgrade upgrade, Action<UpgradeCard> onChosen)
    {
        Upgrade = upgrade;
        groupPanel.color = upgrade.GroupColor;
        groupLabel.text = upgrade.Group;
        icon.sprite = upgrade.Icon;
        nameLabel.text = upgrade.DisplayName;
        descriptionLabel.text = upgrade.Description;
        effectLabel.text = upgrade.EffectText;

        int level = upgrade.CurrentLevel;
        for (int i = 0; i < levelDots.Length; i++)
        {
            levelDots[i].gameObject.SetActive(i < upgrade.MaxLevel);
            levelDots[i].color = i < level ? dotOn : i == level ? dotNext : dotOff;
        }

        button.onClick.AddListener(() => onChosen(this));
        front.SetActive(false);
        SetChoosable(false);
    }

    public void SetChoosable(bool value)
    {
        choosable = value;
        button.interactable = value;
        highlight.SetActive(false);
    }

    // Fare üstüne gelince de klavyedeki gibi "seçili" olsun.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (choosable) EventSystem.current.SetSelectedGameObject(gameObject);
    }

    private void Update()
    {
        if (!choosable) return; // diğer zamanlarda boyutu animasyonlar yönetir
        highlight.SetActive(IsSelected);
        float target = IsSelected ? selectedScale : 1f;
        transform.localScale = Vector3.one * Mathf.Lerp(transform.localScale.x, target, 15f * Time.unscaledDeltaTime);
    }

    // ---------- Animasyonlar ----------

    // Kutudan fırlayıp yerine otur.
    public IEnumerator FlyIn(Vector3 from, Vector3 to)
    {
        yield return UiAnim.Run(0.4f, t =>
        {
            transform.localPosition = Vector3.LerpUnclamped(from, to, UiAnim.Bounce(t));
            transform.localScale = Vector3.one * UiAnim.EaseOut(t);
        });
    }

    // Çevrilme: kart daralır, incecikken yüzü değişir, yeniden genişler.
    public IEnumerator Flip()
    {
        yield return UiAnim.Run(0.14f, t => transform.localScale = new Vector3(1f - t, 1f, 1f));
        back.SetActive(false);
        front.SetActive(true);
        yield return UiAnim.Run(0.24f, t => transform.localScale = new Vector3(UiAnim.Bounce(t), 1f, 1f));
    }

    // Seçilmeyen kartlar küçülüp kaybolur.
    public IEnumerator Vanish()
    {
        float start = transform.localScale.x;
        yield return UiAnim.Run(0.22f, t => transform.localScale = Vector3.one * (start * (1f - t)));
    }

    // Seçilen kart önce büyür, sonra aşağıdaki kutucuğuna uçar.
    public IEnumerator FlyTo(Vector3 worldTarget)
    {
        float start = transform.localScale.x;
        yield return UiAnim.Run(0.28f, t => transform.localScale = Vector3.one * Mathf.LerpUnclamped(start, 1.18f, UiAnim.Bounce(t)));
        yield return UiAnim.Run(0.3f, t => { }); // bir an dursun ki oyuncu ne aldığını görsün

        Vector3 from = transform.position;
        yield return UiAnim.Run(0.38f, t =>
        {
            transform.position = Vector3.Lerp(from, worldTarget, t * t); // gittikçe hızlanır
            transform.localScale = Vector3.one * Mathf.Lerp(1.18f, 0.12f, t * t);
        });
    }
}
