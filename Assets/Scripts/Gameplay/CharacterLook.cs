using System;
using UnityEngine;

// "Görünüş kartı": bir karakter tipinin bütün resimleri tek dosyada.
// Usta için bir kart, her müşteri tipi için birer kart var.
[CreateAssetMenu(menuName = "DonerciUsta/Character Look")]
public class CharacterLook : ScriptableObject
{
    // Bir hareketin (örneğin yürümenin) dört yöndeki kareleri
    [Serializable]
    public class MoveFrames
    {
        public CharacterPose pose;
        public Sprite[] front;
        public Sprite[] back;
        public Sprite[] right;
        public Sprite[] left;
    }

    [Header("Ayakta")]
    public Sprite front;
    public Sprite back;
    public Sprite right;
    public Sprite left;

    [Header("Oturur (yüzü masaya dönük)")]
    public Sprite sitRight;
    public Sprite sitLeft;

    [Header("Hareketler")]
    public MoveFrames[] moves;

    // Doğru kareyi bul. progress: hareketin neresindeyiz? (0 = başı, 1 = sonu)
    public Sprite GetSprite(CharacterPose pose, Facing facing, float progress)
    {
        if (pose == CharacterPose.Sit) return facing == Facing.Right ? sitRight : sitLeft;

        foreach (MoveFrames move in moves)
        {
            if (move.pose != pose) continue;
            Sprite[] frames = Pick(facing, move.front, move.back, move.right, move.left);
            return frames[Mathf.Clamp((int)(progress * frames.Length), 0, frames.Length - 1)];
        }
        return Pick(facing, front, back, right, left); // bu karakterde o hareket yok: ayakta dursun
    }

    private static T Pick<T>(Facing facing, T front, T back, T right, T left)
    {
        switch (facing)
        {
            case Facing.Back: return back;
            case Facing.Right: return right;
            case Facing.Left: return left;
            default: return front;
        }
    }
}
