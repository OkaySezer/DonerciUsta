using UnityEngine;

// Bir güçlendirmenin bilgi kartı (hızlı ayakkabı, keskin göz...).
// Her seviye etkiyi biraz daha büyütür. Ne kadar büyüteceği ve en çok kaç seviye olacağı buradan ayarlanır.
// Kaçıncı seviyede olduğumuzu kart değil, PlayerProgress tutar.
[CreateAssetMenu(menuName = "DonerciUsta/Upgrade")]
public class Upgrade : ScriptableObject
{
    [SerializeField] private string displayName;  // dükkanda görünen adı
    [SerializeField] private string description;  // ne işe yarar
    [SerializeField] private string group;        // kimi güçlendiriyor: "Usta", "Garson", "Dükkan"
    [SerializeField] private Color groupColor = Color.white;
    [SerializeField] private Sprite icon;

    [Header("Etki")]
    [SerializeField] private string effectName;          // "Hız", "Kesme süresi"...
    [SerializeField] private float effectPerLevel = 0.1f; // her seviyede değişim: 0.1 = %10 artar, -0.1 = %10 azalır
    [SerializeField, Min(1)] private int maxLevel = 4;

    public string DisplayName => displayName;
    public string Description => description;
    public string Group => group;
    public Color GroupColor => groupColor;
    public Sprite Icon => icon;
    public int MaxLevel => maxLevel;
    public int CurrentLevel => PlayerProgress.GetLevel(this);
    public bool IsMaxed => CurrentLevel >= maxLevel;

    // Asıl değer bununla çarpılır. Hiç alınmadıysa 1, yani hiçbir şey değişmez.
    public float Multiplier => Mathf.Max(0f, 1f + effectPerLevel * CurrentLevel);

    // Kartta yazan: "Hız +%8"
    public string EffectText
    {
        get
        {
            int percent = Mathf.RoundToInt(Mathf.Abs(effectPerLevel) * 100f);
            return $"{effectName} {(effectPerLevel < 0f ? "-" : "+")}%{percent}";
        }
    }
}
