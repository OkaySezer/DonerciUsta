using UnityEngine;
using UnityEngine.UI;

// Ekrandaki 5 yıldız. İtibar değişince (event) yanan ve sönen yıldızları günceller.
public class StarsView : MonoBehaviour
{
    [SerializeField] private Reputation reputation;
    [SerializeField] private Image[] stars;                                     // soldan sağa yıldız resimleri
    [SerializeField] private Color fullColor = new Color(1f, 0.8f, 0.2f);       // yanan yıldız (altın)
    [SerializeField] private Color emptyColor = new Color(0.3f, 0.25f, 0.22f, 0.8f); // sönmüş yıldız (koyu)

    private void OnEnable()  { reputation.Changed += Show; }
    private void OnDisable() { reputation.Changed -= Show; }

    private void Start()
    {
        Show(reputation.Stars); // ilk değer
    }

    private void Show(int count)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = i < count ? fullColor : emptyColor;
        }
    }
}
