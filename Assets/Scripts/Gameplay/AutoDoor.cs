using System.Collections.Generic;
using UnityEngine;

// Otomatik sürgülü kapı. Önündeki görünmez alana (Trigger) biri girince iki kanat yana kayar,
// alanda kimse kalmayınca kapanır. Kanatlar katıdır: kapalıyken içinden geçilmez.
[RequireComponent(typeof(Collider2D))]
public class AutoDoor : MonoBehaviour
{
    [SerializeField] private Rigidbody2D leftLeaf;
    [SerializeField] private Rigidbody2D rightLeaf;
    [SerializeField] private float slideDistance = 0.95f; // her kanat ne kadar yana kayar
    [SerializeField] private float openSpeed = 6f;
    [SerializeField] private float closeSpeed = 2.5f;     // kapanırken daha yavaş

    private readonly HashSet<Collider2D> people = new HashSet<Collider2D>(); // şu an alanda olanlar
    private Vector2 leftClosed, rightClosed; // kanatların kapalıyken durduğu yer
    private float opened;                    // kanatlar şu an ne kadar kaymış

    public bool IsOpen => people.Count > 0;

    private void Awake()
    {
        leftClosed = leftLeaf.position;
        rightClosed = rightLeaf.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sadece insanlar açar (hepsinde CharacterAnimator var); kapının kendi kanatları sayılmaz.
        if (other.GetComponent<CharacterAnimator>() != null) people.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other) { people.Remove(other); }

    // Fizik nesnesi oynattığımız için FixedUpdate.
    private void FixedUpdate()
    {
        float target = IsOpen ? slideDistance : 0f;
        if (Mathf.Approximately(opened, target)) return;

        opened = Mathf.MoveTowards(opened, target, (IsOpen ? openSpeed : closeSpeed) * Time.fixedDeltaTime);
        leftLeaf.MovePosition(leftClosed + Vector2.left * opened);
        rightLeaf.MovePosition(rightClosed + Vector2.right * opened);
    }
}
