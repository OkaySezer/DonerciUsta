using System.Collections.Generic;
using UnityEngine;

// Menüdeki bir yemeğin tarif kartı: hangi malzemelerden oluşuyor?
// Örn. "Dürüm" = Lavaş + Et,  "Dürüm + Ayran" = Lavaş + Et + Ayran.
// Yeni yemek eklemek için kod yazılmaz, yeni bir kart oluşturulur.
[CreateAssetMenu(menuName = "DonerciUsta/Recipe")]
public class Recipe : ScriptableObject
{
    [SerializeField] private string displayName;              // menüdeki adı
    [SerializeField] private List<Ingredient> ingredients;    // malzemeler (elde birleşme sırasıyla)
    [SerializeField] private int price;                       // fiyatı (₺)

    public string DisplayName => displayName;
    public IReadOnlyList<Ingredient> Ingredients => ingredients;
    public int Price => price;
}
