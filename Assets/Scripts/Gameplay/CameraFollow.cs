using UnityEngine;

// Ustayı yumuşakça takip eden kamera. Haritanın kenarına gelince durur, dışarıyı göstermez.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;          // kimi takip ediyoruz (usta)
    [SerializeField] private float smoothTime = 0.2f;   // büyüdükçe kamera daha geriden gelir
    [SerializeField] private Rect mapBounds;            // kameranın gösterebileceği alan

    private Camera cam;
    private CameraShake shake;
    private Vector3 followPosition; // sarsıntısız, gerçek takip yeri
    private Vector3 velocity; // SmoothDamp'in kendi hesabı için tuttuğu hız

    private void Awake()
    {
        cam = GetComponent<Camera>();
        shake = GetComponent<CameraShake>();
    }

    private void Start()
    {
        followPosition = GetWantedPosition(); // oyun başında kaymadan doğrudan ustada başla
    }

    // LateUpdate: usta o karede hareket ettikten SONRA çalışır, böylece görüntü titremez.
    private void LateUpdate()
    {
        followPosition = Vector3.SmoothDamp(followPosition, GetWantedPosition(), ref velocity, smoothTime);
        transform.position = shake == null ? followPosition : followPosition + shake.Offset;
    }

    private Vector3 GetWantedPosition()
    {
        // Kameranın gördüğü alanın yarısı (orthographicSize = yarım yükseklik).
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float x = ClampAxis(target.position.x, mapBounds.xMin, mapBounds.xMax, halfWidth);
        float y = ClampAxis(target.position.y, mapBounds.yMin, mapBounds.yMax, halfHeight);
        return new Vector3(x, y, transform.position.z);
    }

    private static float ClampAxis(float value, float min, float max, float half)
    {
        if (max - min <= half * 2f) return (min + max) / 2f; // harita ekrandan küçükse ortala
        return Mathf.Clamp(value, min + half, max - half);
    }

    // Kamera seçiliyken harita sınırını Scene'de göster.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(mapBounds.center, mapBounds.size);
    }
}
