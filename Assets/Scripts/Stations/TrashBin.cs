using UnityEngine;

// Çöp kutusu: E'ye basınca ustanın elindeki her şeyi atar.
// Yanlış hazırlanan döneri atıp baştan başlamak için.
public class TrashBin : MonoBehaviour, IInteractable
{
    public float HoldTime => 0f;  // tek basış yeter

    public bool CanInteract(PlayerCarry carry)
    {
        return carry.Items.Count > 0;  // eli boşsa atacak bir şey yok
    }

    public void Interact(PlayerCarry carry)
    {
        carry.Clear();
    }
}
