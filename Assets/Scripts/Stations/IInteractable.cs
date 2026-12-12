// "E ile kullanılabilir" her şeyin uyması gereken kural.
// Tezgah, çöp, müşteri... hepsi bu kurala uyarsa usta hepsiyle aynı şekilde etkileşir.
public interface IInteractable
{
    float HoldTime { get; }                 // E'ye kaç saniye basılı tutulacak? (0 = tek basış yeter)
    bool CanInteract(PlayerCarry carry);    // şu an kullanılabilir mi?
    void Interact(PlayerCarry carry);       // işini yap
}
