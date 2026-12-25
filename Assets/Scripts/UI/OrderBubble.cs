using UnityEngine;

// Müşterinin başının üstündeki sipariş balonu.
// Ustanın elindekileri gösteren CarryView ile aynı fikir:
// malzeme resimleri üst üste konunca birleşmiş yemek görünür.
public class OrderBubble : MonoBehaviour
{
    [SerializeField] private GameObject visuals;      // balon + resimler (açıp kapatmak için)
    [SerializeField] private SpriteRenderer[] slots;  // malzeme resimlerinin konduğu yerler
    [SerializeField] private GameObject angryMark;    // kedi rahatsız ederken görünen sinir işareti

    private void Awake()
    {
        Hide(); // müşteri oturana kadar balon görünmesin
    }

    public void Show(Order order)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].sprite = i < order.Ingredients.Count ? order.Ingredients[i].Icon : null;
        }
        visuals.SetActive(true);
    }

    public void SetAngry(bool angry)
    {
        angryMark.SetActive(angry);
    }

    public void Hide()
    {
        visuals.SetActive(false);
    }
}
