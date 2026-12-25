using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Masa: sandalyelerinin önündeki kirli tabakları gösterir ve E'ye basılı tutunca temizlenir.
// Müşteri yemeğini bitirip kalkınca sandalyesi "kirli" olur; masa temizlenene kadar oraya kimse oturamaz.
public class Table : MonoBehaviour, IInteractable
{
    [SerializeField] private int number = 1;             // masa numarası (sipariş kartında da bu yazar)
    [SerializeField] private TMP_Text numberLabel;       // masanın üstündeki numara yazısı
    [SerializeField] private Sprite dirtyPlate;          // kirli tabak resmi
    [SerializeField] private float cleanTime = 1.5f;     // temizlemek için E kaç saniye basılı tutulur
    [SerializeField] private float plateSideOffset = 0.45f; // tabak, masanın ortasından sandalye tarafına ne kadar kayık

    private readonly Dictionary<Seat, GameObject> plates = new Dictionary<Seat, GameObject>();

    public int Number => number;
    public bool HasCat { get; set; }                 // dibinde kedi oturuyor mu? (kedi yazar, müşteriler okur)
    public Collider2D Collider { get; private set; } // garson masayı bununla "görür"

    private void Awake()
    {
        Collider = GetComponent<Collider2D>();
        if (numberLabel != null) numberLabel.text = number.ToString();

        // Her sandalye için masanın üstüne bir tabak koy (başta gizli).
        foreach (Seat seat in GetComponentsInChildren<Seat>())
        {
            plates[seat] = CreatePlate(seat);
            seat.DirtyChanged += OnSeatDirtyChanged; // sandalye kirlenince/temizlenince haber al
        }
    }

    private void OnDestroy()
    {
        foreach (Seat seat in plates.Keys) seat.DirtyChanged -= OnSeatDirtyChanged;
    }

    private GameObject CreatePlate(Seat seat)
    {
        GameObject plate = new GameObject("KirliTabak");
        plate.transform.SetParent(transform, false);

        // Sandalye hangi taraftaysa tabak masanın o yarısında dursun.
        float side = Mathf.Sign(seat.transform.localPosition.x);
        // Biraz aşağıda: masanın ayak hizasından önde olunca masanın ÖNÜNE çizilir.
        // (Resim yine de masanın üstünde görünür, çünkü resmin pivotu çok aşağıda.)
        plate.transform.localPosition = new Vector3(side * plateSideOffset, -0.005f, 0f);

        SpriteRenderer sr = plate.AddComponent<SpriteRenderer>();
        sr.sprite = dirtyPlate;
        sr.spriteSortPoint = SpriteSortPoint.Pivot;
        plate.SetActive(false);
        return plate;
    }

    private void OnSeatDirtyChanged(Seat seat)
    {
        plates[seat].SetActive(seat.IsDirty);
    }

    // ---------- Temizleme (E basılı tut) ----------

    public float HoldTime => cleanTime;

    // Kirli tabak varsa ve ustanın eli boşsa temizlenebilir.
    // (Elinde yemek varken yanlışlıkla masa silmeye başlamasın.)
    public bool CanInteract(PlayerCarry carry)
    {
        return carry.Items.Count == 0 && HasDirtyPlate();
    }

    public void Interact(PlayerCarry carry)
    {
        CleanAll();
    }

    public bool HasDirtyPlate()
    {
        foreach (Seat seat in plates.Keys)
            if (seat.IsDirty) return true;
        return false;
    }

    // Masa kullanılıyor mu? (Bir sandalyesi dolu, ayrılmış ya da kirli.) Garson hangi masalara bakacağını buradan bilir.
    public bool InUse
    {
        get
        {
            foreach (Seat seat in plates.Keys)
                if (!seat.IsFree) return true;
            return false;
        }
    }

    // Kirli tabağı olan ilk sandalye (garson temizlemek için oraya yürür). Yoksa null.
    public Seat GetDirtySeat()
    {
        foreach (Seat seat in plates.Keys)
            if (seat.IsDirty) return seat;
        return null;
    }

    public void CleanAll()
    {
        foreach (Seat seat in plates.Keys) seat.Clean();
        Debug.Log(name + " temizlendi.");
    }
}
