using UnityEngine;

// "Görünüş kartı": bir karakter tipinin bütün resimleri tek dosyada.
// Usta için bir kart, her müşteri tipi için birer kart var.
[CreateAssetMenu(menuName = "DonerciUsta/Character Look")]
public class CharacterLook : ScriptableObject
{
    [Header("Ayakta")]
    public Sprite front;
    public Sprite back;
    public Sprite right;
    public Sprite left;

    [Header("Oturur (yüzü masaya dönük)")]
    public Sprite sitRight;
    public Sprite sitLeft;
}
