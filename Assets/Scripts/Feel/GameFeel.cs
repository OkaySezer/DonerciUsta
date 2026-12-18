using UnityEngine;

// Oyunda olanları dinler ve hissini verir: hangi olayda ekran ne kadar sallanacak, ne kadar yavaşlayacak?
// Hırsız ya da yıldız kodu sarsıntıyı bilmez; bütün bağlantı burada durur.
public class GameFeel : MonoBehaviour
{
    [SerializeField] private CameraShake shake;
    [SerializeField] private HitStop hitStop;
    [SerializeField] private Reputation reputation;
    [SerializeField] private ThiefSpawner thieves;

    [Header("Sarsıntı gücü (0-1)")]
    [SerializeField, Range(0f, 1f)] private float starLost = 0.85f; // müşteri kızıp gitti
    [SerializeField, Range(0f, 1f)] private float robbed = 1f;      // hırsız parayı aldı
    [SerializeField, Range(0f, 1f)] private float thiefHit = 0.45f;   // hırsıza vurduk
    [SerializeField, Range(0f, 1f)] private float thiefFainted = 0.7f; // hırsız bayıldı

    [Header("Yavaşlama (saniye)")]
    [SerializeField] private float robbedStop = 0.08f;
    [SerializeField] private float hitPause = 0.06f;
    [SerializeField] private float faintPause = 0.12f;

    private int lastStars;

    private void OnEnable()
    {
        reputation.Changed += OnStarsChanged;
        thieves.Robbed += OnRobbed;
        thieves.ThiefHit += OnThiefHit;
        thieves.ThiefFainted += OnThiefFainted;
    }

    private void OnDisable()
    {
        reputation.Changed -= OnStarsChanged;
        thieves.Robbed -= OnRobbed;
        thieves.ThiefHit -= OnThiefHit;
        thieves.ThiefFainted -= OnThiefFainted;
    }

    private void OnStarsChanged(int stars)
    {
        if (stars < lastStars) shake.Shake(starLost); // gün başında yıldızlar dolarken sallama
        lastStars = stars;
    }

    private void OnRobbed()
    {
        shake.Shake(robbed);
        hitStop.Play(robbedStop);
    }

    private void OnThiefHit()
    {
        shake.Shake(thiefHit);
        hitStop.Play(hitPause);
    }

    private void OnThiefFainted()
    {
        shake.Shake(thiefFainted);
        hitStop.Play(faintPause);
    }
}
