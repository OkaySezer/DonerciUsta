using TMPro;
using UnityEngine;

// Malzeme veren tezgah: ustanın eline kendi malzemesini koyar.
// Lavaş, döner, domates... hepsi bu script'i kullanır, sadece Inspector'daki ayarları farklıdır.
public class IngredientStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Ingredient ingredient;  // bu tezgah hangi malzemeyi veriyor?
    [SerializeField] private Ingredient required;    // önce elde ne olmalı? (boşsa şart yok)
    [SerializeField] private float holdTime;         // E'ye kaç saniye basılı tutulacak? (0 = tek basış)

    [SerializeField] private Upgrade holdUpgrade;    // süreyi kısaltan güçlendirme (döner: "Keskin Bıçak", yoksa boş)

    [Header("Günle açılan tezgah (marul, domates, soğan)")]
    [SerializeField] private GameStateManager game;  // boşsa tezgah her gün açıktır
    [SerializeField] private Sprite closedSprite;    // kapalıyken: kasanın üstü kareli örtüyle kapalı
    [SerializeField] private GameObject closedLabel; // örtünün üstündeki etiket (malzeme resmi + gün)
    [SerializeField] private TMP_Text closedDayText; // etiketteki "Gün 3" yazısı

    private bool isOpen = true;

    public float HoldTime => holdUpgrade == null ? holdTime : holdTime * holdUpgrade.Multiplier;

    private void Start()
    {
        if (game == null) return; // lavaş, döner, ayran: hep açık

        // Hangi gün hangi malzeme var, gün kartında yazar.
        isOpen = game.Day.HasExtra(ingredient);
        closedLabel.SetActive(!isOpen);
        if (isOpen) return;

        GetComponent<SpriteRenderer>().sprite = closedSprite; // örtüyü ser
        closedDayText.text = "Gün " + game.FirstDayWith(ingredient);
    }

    public bool CanInteract(PlayerCarry carry)
    {
        if (!isOpen) return false;                                       // günü gelmedi
        if (carry.Has(ingredient)) return false;                         // aynısı zaten elinde
        if (required != null && !carry.Has(required)) return false;      // önce gerekeni almalı
        return true;
    }

    public void Interact(PlayerCarry carry)
    {
        carry.Add(ingredient);
    }
}
