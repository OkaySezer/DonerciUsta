using System.Collections.Generic;
using UnityEngine;

// Ekranın üstündeki sipariş şeridi. Müşteri ekranın dışında otursa bile ne istediği buradan görünür.
// Müşterileri aramaz: CustomerSpawner "sipariş açıldı / kapandı" diye haber verir,
// o da kart ekler ya da kaldırır. Kartları yan yana dizmeyi HorizontalLayoutGroup yapar.
public class OrderBoard : MonoBehaviour
{
    [SerializeField] private CustomerSpawner shop;
    [SerializeField] private OrderCard cardPrefab;
    [SerializeField] private float cardWidth = 140f; // bir kartın aralığıyla birlikte kapladığı yer
    [SerializeField] private float maxWidth = 1250f; // soldaki ve sağdaki panellerin arasında kalan yer

    // Hangi müşterinin kartı hangisi?
    private readonly Dictionary<Customer, OrderCard> cards = new Dictionary<Customer, OrderCard>();

    private void OnEnable()
    {
        shop.OrderOpened += AddCard;
        shop.OrderClosed += RemoveCard;
    }

    private void OnDisable()
    {
        shop.OrderOpened -= AddCard;
        shop.OrderClosed -= RemoveCard;
    }

    private void AddCard(Customer customer)
    {
        OrderCard card = Instantiate(cardPrefab, transform); // yeni kart en sağa eklenir
        card.Show(customer);
        cards[customer] = card;
        FitToScreen();
    }

    private void RemoveCard(Customer customer)
    {
        if (!cards.TryGetValue(customer, out OrderCard card)) return;
        cards.Remove(customer);
        Destroy(card.gameObject);
        FitToScreen();
    }

    // Çok kart varsa şeridi biraz küçült ki kenardaki panellerin üstüne binmesin.
    private void FitToScreen()
    {
        float needed = cards.Count * cardWidth;
        float scale = needed > maxWidth ? maxWidth / needed : 1f;
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
