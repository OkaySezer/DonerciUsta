using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Masada bırakılan bahşiş. Usta yanına gelince (Trigger alanına girince) kendiliğinden toplanır.
[RequireComponent(typeof(Collider2D))]
public class TipPickup : MonoBehaviour
{
    [SerializeField] private Transform coin;
    [SerializeField] private ParticleSystem sparkles;
    [SerializeField] private TMP_Text label;              // "+20"
    [SerializeField] private int sparklesOnCollect = 12;
    [SerializeField] private float bobHeight = 0.06f;     // coin beklerken hafifçe inip çıkar
    [SerializeField] private float flyTime = 0.2f;        // ustaya uçma süresi
    [SerializeField] private float textTime = 0.8f;       // yazının yükselip kaybolma süresi
    [SerializeField] private Vector3 handHeight = new Vector3(0f, 1.2f, 0f); // ayaktan ne kadar yukarı uçsun

    public event Action<TipPickup> Collected;

    private Wallet wallet;
    private int amount;
    private bool collected;
    private Vector3 coinPlace;

    // Bahşişi bırakan çağırır.
    public void Setup(int amount, Wallet wallet)
    {
        this.amount = amount;
        this.wallet = wallet;
    }

    private void Awake()
    {
        coinPlace = coin.localPosition;
        label.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!collected) coin.localPosition = coinPlace + Vector3.up * (Mathf.Abs(Mathf.Sin(Time.time * 3f)) * bobHeight);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Müşteri ve garson da buradan geçer; sadece usta toplayabilir.
        if (collected || !other.TryGetComponent(out PlayerCarry player)) return;

        collected = true;
        wallet.Add(amount);      // para hemen kasaya girer, gerisi sadece gösteri
        Collected?.Invoke(this);
        StartCoroutine(FlyTo(player.transform));
    }

    private IEnumerator FlyTo(Transform player)
    {
        Vector3 from = coin.position;
        for (float time = 0f; time < flyTime; time += Time.deltaTime)
        {
            float t = time / flyTime;
            coin.position = Vector3.Lerp(from, player.position + handHeight, t * t); // gittikçe hızlanır
            yield return null;
        }

        Vector3 place = player.position + handHeight;
        coin.gameObject.SetActive(false);
        sparkles.Stop(); // beklerken çıkan tek tük parıltılar bitsin
        sparkles.transform.position = place;
        sparkles.Emit(sparklesOnCollect);

        label.text = "+" + amount;
        label.gameObject.SetActive(true);
        for (float time = 0f; time < textTime; time += Time.deltaTime)
        {
            float t = time / textTime;
            label.transform.position = place + Vector3.up * (0.9f + t * 0.7f);
            label.alpha = 1f - t * t;
            yield return null;
        }
        Destroy(gameObject);
    }
}
