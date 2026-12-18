using UnityEngine;
using UnityEngine.UI;

// Ana menüde dükkanın önünden geçen müşteri. Ekrandan çıkınca başka biri olarak geri gelir.
// (Menüde fizik yok, o yüzden yürüme karelerini karttan kendisi sırayla gösterir.)
public class MenuWalker : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private CharacterLook[] looks;   // geçebilecek müşteri tipleri
    [SerializeField] private float speed = 130f;      // piksel/saniye
    [SerializeField] private float edge = 1100f;      // ekranın ortasından ne kadar uzakta kaybolur
    [SerializeField] private float stepsPerSecond = 1.3f; // saniyede kaç adım döngüsü

    private RectTransform rt;
    private CharacterLook look;
    private Vector2 startPivot;
    private float startY;
    private int direction; // 1 = sağa, -1 = sola

    private Facing Side => direction > 0 ? Facing.Right : Facing.Left;

    private void Awake()
    {
        rt = (RectTransform)transform;
        startPivot = rt.pivot;
        startY = rt.anchoredPosition.y;
        BecomeSomeone(rt.anchoredPosition.x); // başlangıçta olduğu yerden yürüsün
    }

    private void Update()
    {
        rt.anchoredPosition += Vector2.right * (direction * speed * Time.deltaTime);
        image.sprite = look.GetSprite(CharacterPose.Walk, Side, Mathf.Repeat(Time.time * stepsPerSecond, 1f));

        float x = rt.anchoredPosition.x;
        if (Mathf.Abs(x) > edge) BecomeSomeone(Mathf.Sign(x) * edge);
    }

    // Rastgele bir müşteri seç ve ekranın ortasına doğru yürüt.
    private void BecomeSomeone(float x)
    {
        direction = x > 0f ? -1 : 1;
        look = looks[Random.Range(0, looks.Length)];

        // Ayakta duran resimde ayaklar nereye basıyorsa, yürürken de oraya bassın.
        Sprite standing = direction > 0 ? look.right : look.left;
        image.sprite = standing;
        image.SetNativeSize();
        float scale = rt.sizeDelta.y / standing.rect.height;
        float feetY = startY + (standing.pivot.y - startPivot.y * standing.rect.height) * scale;

        Sprite walking = look.GetSprite(CharacterPose.Walk, Side, 0f);
        image.sprite = walking;
        image.SetNativeSize();
        rt.pivot = walking.pivot / walking.rect.size; // ayak noktasından tut
        rt.anchoredPosition = new Vector2(x, feetY);
    }
}
