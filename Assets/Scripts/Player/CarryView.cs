using UnityEngine;

// Ustanın elindekileri kafasının üstünde gösterir.
// Her karede bakmaz, sadece PlayerCarry "değişti" diye haber verince yenilenir.
public class CarryView : MonoBehaviour
{
    [SerializeField] private PlayerCarry carry;
    [SerializeField] private SpriteRenderer[] slots;  // resimlerin üst üste konduğu yerler

    private void OnEnable()
    {
        carry.Changed += Refresh;  // haberi dinlemeye başla
        Refresh();
    }

    private void OnDisable()
    {
        carry.Changed -= Refresh;  // dinlemeyi bırak
    }

    private void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].sprite = i < carry.Items.Count ? carry.Items[i].Icon : null;
        }
    }
}
