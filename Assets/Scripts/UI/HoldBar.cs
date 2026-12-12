using UnityEngine;

// Ustanın üstünde dolan çubuk. E'ye basılı tutarken görünür, bırakınca kaybolur.
public class HoldBar : MonoBehaviour
{
    [SerializeField] private GameObject visuals;  // çubuğun resimleri (açıp kapatmak için)
    [SerializeField] private Transform fill;      // dolan renkli kısım

    private PlayerInteract player;

    private void Awake()
    {
        player = GetComponentInParent<PlayerInteract>();  // çubuk Player'ın içinde durduğu için üstünde arar
    }

    private void Update()
    {
        float progress = player.HoldProgress;

        visuals.SetActive(progress > 0f);
        fill.localScale = new Vector3(progress, 1f, 1f);  // genişliği doluluk kadar
    }
}
