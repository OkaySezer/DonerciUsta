using UnityEngine;

// Ustanın yaptıklarını animasyona çevirir: elinde yiyecek varsa kollarını kaldırır,
// E'ye basılı tutarken çalışır, hırsıza vururken yumruk atar.
[RequireComponent(typeof(CharacterAnimator))]
public class PlayerAnimation : MonoBehaviour
{
    private CharacterAnimator animator;
    private CharacterFacing facing;
    private PlayerCarry carry;
    private PlayerInteract interact;

    private void Awake()
    {
        animator = GetComponent<CharacterAnimator>();
        facing = GetComponent<CharacterFacing>();
        carry = GetComponent<PlayerCarry>();
        interact = GetComponent<PlayerInteract>();
    }

    private void OnEnable()
    {
        carry.Changed += OnCarryChanged;
        interact.HoldChanged += OnHoldChanged;
        interact.Used += OnUsed;
    }

    private void OnDisable()
    {
        carry.Changed -= OnCarryChanged;
        interact.HoldChanged -= OnHoldChanged;
        interact.Used -= OnUsed;
    }

    private void OnCarryChanged() { animator.SetCarrying(carry.Items.Count > 0); }

    private void OnUsed(IInteractable thing)
    {
        FaceTo(thing);
        if (thing is Thief) animator.PlayHit();
    }

    private void OnHoldChanged(IInteractable thing)
    {
        if (thing != null) FaceTo(thing);
        animator.SetWorking(thing != null);
    }

    // Kullandığı şeye dön.
    private void FaceTo(IInteractable thing)
    {
        if (thing is Component component) facing.Face(component.transform.position - transform.position);
    }
}
