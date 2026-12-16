using UnityEngine;

// Bir iş gününün (level'ın) ayar kartı: ne kadar sürer, hedef ne, kaç yıldızla başlanır?
// Gün 2'yi zorlaştırmak için kod değil, yeni bir kart yeterli.
[CreateAssetMenu(menuName = "DonerciUsta/Day Config")]
public class DayConfig : ScriptableObject
{
    [SerializeField] private string displayName = "Gün 1";
    [SerializeField] private float duration = 180f;  // gerçek saniye olarak gün uzunluğu
    [SerializeField] private int openHour = 10;      // dükkan açılış saati (ekranda)
    [SerializeField] private int closeHour = 22;     // kapanış saati (ekranda)
    [SerializeField] private int moneyGoal = 500;    // günü geçmek için gereken kazanç
    [SerializeField] private int startStars = 5;     // başlangıç itibarı

    public string DisplayName => displayName;
    public float Duration => duration;
    public int OpenHour => openHour;
    public int CloseHour => closeHour;
    public int MoneyGoal => moneyGoal;
    public int StartStars => startStars;
}
