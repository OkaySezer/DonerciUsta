using UnityEngine;

// Malzeme veren tezgah: ustanın eline kendi malzemesini koyar.
// Lavaş, döner, domates... hepsi bu script'i kullanır, sadece Inspector'daki ayarları farklıdır.
public class IngredientStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Ingredient ingredient;  // bu tezgah hangi malzemeyi veriyor?
    [SerializeField] private Ingredient required;    // önce elde ne olmalı? (boşsa şart yok)
    [SerializeField] private float holdTime;         // E'ye kaç saniye basılı tutulacak? (0 = tek basış)

    [SerializeField] private Upgrade holdUpgrade;    // süreyi kısaltan güçlendirme (döner: "Keskin Bıçak", yoksa boş)

    public float HoldTime => holdUpgrade == null ? holdTime : holdTime * holdUpgrade.Multiplier;

    public bool CanInteract(PlayerCarry carry)
    {
        if (carry.Has(ingredient)) return false;                         // aynısı zaten elinde
        if (required != null && !carry.Has(required)) return false;      // önce gerekeni almalı
        return true;
    }

    public void Interact(PlayerCarry carry)
    {
        carry.Add(ingredient);
    }
}
