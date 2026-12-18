// Karakterin yapabildiği hareketler. Animator'daki her durum bunlardan birini seçer.
// (Sayılar animasyon dosyalarında yazılı, sırayı değiştirme; yenisini sona ekle.)
public enum CharacterPose
{
    Idle = 0,
    Walk = 1,
    Run = 2,
    CarryIdle = 3, // elinde bir şeyle duruyor
    CarryRun = 4,  // elinde bir şeyle koşuyor
    Work = 5,      // döner kesiyor, masa siliyor, kasayı açıyor
    Hit = 6,       // vuruyor
    Sit = 7,
    Fall = 8       // yere düşüyor
}
