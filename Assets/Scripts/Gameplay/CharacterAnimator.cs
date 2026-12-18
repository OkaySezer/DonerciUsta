using UnityEngine;

// Oyunla Animator arasındaki köprü. Usta, müşteri, garson ve hırsız hep bunu kullanır.
//
//   1) Animator'a haber verir: ne kadar hızlı gidiyor, çalışıyor mu, oturdu mu, vurdu mu?
//   2) Animator hangi durumda olduğumuzu seçer (Idle, Walk, Run...) ve aşağıdaki pose ile progress'i oynatır.
//   3) Biz de görünüş kartından o hareketin, o yöndeki, o karesini alıp gösteririz.
//
// Böylece bütün karakterler TEK Animator'ı paylaşır, sadece görünüş kartları farklıdır.
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterFacing))]
public class CharacterAnimator : MonoBehaviour
{
    [Header("Bir tam adım döngüsünde kaç birim yol gider? (ayak kaymasın diye)")]
    [SerializeField, Min(0.1f)] private float walkStride = 1.2f;
    [SerializeField, Min(0.1f)] private float runStride = 1.7f;
    [SerializeField] private float stopDelay = 0.06f; // bu kadar saniye durmadan "durdu" sayma

    [Header("Bunları animasyon değiştirir, elle dokunma")]
    [SerializeField] private float pose;      // CharacterPose sayısı
    [SerializeField] private float progress;  // hareketin neresinde: 0 = başı, 1 = sonu

    // Animator'daki ayarların adları. Yazı yerine sayı (hash) kullanmak daha hızlıdır.
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int WalkPace = Animator.StringToHash("WalkPace");
    private static readonly int RunPace = Animator.StringToHash("RunPace");
    private static readonly int Carrying = Animator.StringToHash("Carrying");
    private static readonly int Working = Animator.StringToHash("Working");
    private static readonly int Sitting = Animator.StringToHash("Sitting");
    private static readonly int Down = Animator.StringToHash("Down");
    private static readonly int Hit = Animator.StringToHash("Hit");

    private Animator animator;
    private CharacterFacing facing;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private float stillTime; // kaç saniyedir duruyor

    private void Awake()
    {
        animator = GetComponent<Animator>();
        facing = GetComponent<CharacterFacing>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float speed = rb.linearVelocity.magnitude;

        // Yolun köşelerinde bir anlık durma olur; adımlar takılmasın diye çok kısa durmaları sayma.
        stillTime = speed < 0.1f ? stillTime + Time.deltaTime : 0f;
        if (stillTime > 0f && stillTime < stopDelay) return;

        animator.SetFloat(Speed, speed);
        animator.SetFloat(WalkPace, speed / walkStride); // hızlı giden daha sık adım atar
        animator.SetFloat(RunPace, speed / runStride);
    }

    // Animator, Update'ten SONRA çalışır. LateUpdate ondan da sonra: yani seçtiği kare hazır.
    private void LateUpdate()
    {
        sr.sprite = facing.Look.GetSprite((CharacterPose)Mathf.RoundToInt(pose), facing.Direction, progress);
    }

    public void SetCarrying(bool value) { animator.SetBool(Carrying, value); }
    public void SetWorking(bool value)  { animator.SetBool(Working, value); }
    public void SetSitting(bool value)  { animator.SetBool(Sitting, value); }
    public void SetDown(bool value)     { animator.SetBool(Down, value); }
    public void PlayHit()               { animator.SetTrigger(Hit); }
}
