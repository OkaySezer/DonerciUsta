using UnityEngine;

// Müşterinin başının üstündeki sipariş balonu.
// Ustanın elindekileri gösteren CarryView ile aynı fikir:
// malzeme resimleri üst üste konunca birleşmiş yemek görünür.
public class OrderBubble : MonoBehaviour
{
    [SerializeField] private GameObject visuals;      // balon + resimler (açıp kapatmak için)
    [SerializeField] private SpriteRenderer[] slots;  // malzeme resimlerinin konduğu yerler

    private void Awake()
    {
        Hide(); // müşteri oturana kadar balon görünmesin
    }

    public void Show(Recipe recipe)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].sprite = i < recipe.Ingredients.Count ? recipe.Ingredients[i].Icon : null;
        }
        visuals.SetActive(true);
    }

    public void Hide()
    {
        visuals.SetActive(false);
    }
}
