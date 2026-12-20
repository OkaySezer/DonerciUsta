using System;
using UnityEngine;

// Tezgahın üstündeki yazar kasa. Parayı tutmaz (onu Wallet tutar), hırsızın hedefi budur.
// Soyulurken kırmızı yanıp söner.
public class CashRegister : MonoBehaviour
{
    [SerializeField] private Transform standPoint;                        // hırsızın durup kasayı açtığı yer
    [SerializeField] private Color alarmColor = new Color(1f, 0.35f, 0.3f);
    [SerializeField] private float blinkSpeed = 5f;

    private SpriteRenderer sr;
    private bool alarm;

    public event Action<bool> AlarmChanged; // alarm başladı ya da sustu (ses dinler)

    public Vector3 StandPoint => standPoint.position;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetAlarm(bool on)
    {
        if (on != alarm) AlarmChanged?.Invoke(on);
        alarm = on;
        if (!on) sr.color = Color.white;
    }

    private void Update()
    {
        if (!alarm) return;
        // PingPong: 0 → 1 → 0 → 1... Beyaz ile kırmızı arasında gidip gelir.
        sr.color = Color.Lerp(Color.white, alarmColor, Mathf.PingPong(Time.time * blinkSpeed, 1f));
    }
}
