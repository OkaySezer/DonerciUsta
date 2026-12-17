using TMPro;
using UnityEngine;

// Dükkanın günle açılan bir bölümü (arka salon, bahçe).
// Günü gelmediyse: karartma, şeritler ve görünmez engel açık, masalar kapalı.
// Günü geldiyse: tam tersi.
//
// DefaultExecutionOrder(-100): diğer script'lerden ÖNCE çalışır. Böylece yol haritası (GridManager),
// görevli (SeatManager) ve garson masaları ararken hangi masaların açık olduğu çoktan belli olur.
[DefaultExecutionOrder(-100)]
public class ShopSection : MonoBehaviour
{
    [SerializeField] private GameStateManager game;
    [SerializeField] private int openDay = 2;            // kaçıncı gün açılır? (buradan değiştirilebilir)
    [SerializeField] private GameObject closedContent;   // kapalıyken görünenler (karartma, şerit, engel)
    [SerializeField] private GameObject openContent;     // açılınca gelenler (masalar)
    [SerializeField] private TMP_Text sign;              // "Gün 2'de açılacak" tabelası

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        IsOpen = game.DayNumber >= openDay;
        closedContent.SetActive(!IsOpen);
        openContent.SetActive(IsOpen);
        sign.text = "KAPALI\n<size=60%>" + openDay + ". gün açılacak</size>";
    }
}
