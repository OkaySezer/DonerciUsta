using UnityEngine;

// Bir malzemenin bilgi kartı (lavaş, et, domates...).
// Yeni malzeme eklemek için kod yazılmaz, yeni bir kart oluşturulur.
[CreateAssetMenu(menuName = "DonerciUsta/Ingredient")]
public class Ingredient : ScriptableObject
{
    [SerializeField] private string displayName;  // oyunda görünecek adı
    [SerializeField] private Sprite icon;         // resmi
    [SerializeField] private int extraPrice;      // siparişe ekstra olarak eklenirse fiyatı (₺)

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public int ExtraPrice => extraPrice;
}
