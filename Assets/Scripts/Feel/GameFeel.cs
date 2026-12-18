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
    [SerializeField, Range(0f, 1f)] private float caught = 0.5f;    // hırsızı yakaladık

    [Header("Yavaşlama (saniye)")]
    [SerializeField] private float robbedStop = 0.08f;
    [SerializeField] private float caughtStop = 0.1f;

    private int lastStars;

    private void OnEnable()
    {
        reputation.Changed += OnStarsChanged;
        thieves.Robbed += OnRobbed;
        thieves.ThiefCaught += OnCaught;
    }

    private void OnDisable()
    {
        reputation.Changed -= OnStarsChanged;
        thieves.Robbed -= OnRobbed;
        thieves.ThiefCaught -= OnCaught;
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

    private void OnCaught()
    {
        shake.Shake(caught);
        hitStop.Play(caughtStop);
    }
}
