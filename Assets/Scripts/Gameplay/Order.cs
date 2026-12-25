using System.Collections.Generic;
using UnityEngine;

// Bir müşterinin siparişi: menüden bir yemek + müşterinin canının istediği ekstralar.
// Örn. "Dürüm" + marul + soğan. Ekstralar rastgele seçilir, bu yüzden her müşteri farklı ister.
public class Order
{
    private readonly List<Ingredient> ingredients = new List<Ingredient>();

    public IReadOnlyList<Ingredient> Ingredients => ingredients;
    public int Price { get; private set; }

    // extras: bugün dükkanda olan ekstralar (marul, domates, soğan)
    // extraChance: müşterinin her birini isteme ihtimali (0.5 = yarı yarıya)
    public Order(Recipe recipe, IReadOnlyList<Ingredient> extras, float extraChance)
    {
        ingredients.AddRange(recipe.Ingredients);
        Price = recipe.Price;

        // Her ekstra için ayrı ayrı yazı tura at: hepsi de gelebilir, hiçbiri de.
        foreach (Ingredient extra in extras)
        {
            if (Random.value >= extraChance) continue; // bunu istemiyor

            ingredients.Add(extra);
            Price += extra.ExtraPrice;
        }
    }
}
