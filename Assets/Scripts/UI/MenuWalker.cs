using UnityEngine;
using UnityEngine.UI;

// Ana menüde dükkanın önünden geçen müşteri. Ekrandan çıkınca başka biri olarak geri gelir.
public class MenuWalker : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private CharacterLook[] looks;   // geçebilecek müşteri tipleri
    [SerializeField] private float speed = 130f;      // piksel/saniye
    [SerializeField] private float edge = 1100f;      // ekranın ortasından ne kadar uzakta kaybolur
    [SerializeField] private float stepHeight = 10f;  // adım atarken zıplama
    [SerializeField] private float stepSpeed = 9f;

    private RectTransform rt;
    private float groundY;
    private int direction; // 1 = sağa, -1 = sola

    private void Awake()
    {
        rt = (RectTransform)transform;
        groundY = rt.anchoredPosition.y;
        BecomeSomeone(rt.anchoredPosition.x); // başlangıçta olduğu yerden yürüsün
    }

    private void Update()
    {
        float x = rt.anchoredPosition.x + direction * speed * Time.deltaTime;
        float hop = Mathf.Abs(Mathf.Sin(Time.time * stepSpeed)) * stepHeight;
        rt.anchoredPosition = new Vector2(x, groundY + hop);

        if (Mathf.Abs(x) > edge) BecomeSomeone(Mathf.Sign(x) * edge);
    }

    // Rastgele bir müşteri seç ve ekranın ortasına doğru yürüt.
    private void BecomeSomeone(float x)
    {
        direction = x > 0f ? -1 : 1;
        CharacterLook look = looks[Random.Range(0, looks.Length)];
        image.sprite = direction > 0 ? look.right : look.left;
        image.SetNativeSize();
        rt.anchoredPosition = new Vector2(x, groundY);
    }
}
