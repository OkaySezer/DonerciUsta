// Oyundaki bütün ses efektlerinin adları.
// (Sayılar SesBankasi dosyasında yazılı, sırayı değiştirme; yenisini sona ekle.)
public enum GameSound
{
    DoorBell = 0,      // müşteri girdi
    OrderOpened = 1,   // sipariş verdi
    OrderServed = 2,   // doğru sipariş teslim edildi
    OrderWrong = 3,    // yanlış sipariş
    Money = 4,         // kasaya para girdi
    StarLost = 5,      // müşteri kızıp gitti
    PickUp = 6,        // usta eline bir şey aldı
    Trash = 7,         // çöpe attı
    TableClean = 8,    // masa temizlendi
    Cutting = 9,       // döner kesiyor (döngü)
    Wiping = 10,       // masa siliyor (döngü)
    Dash = 11,
    Tired = 12,        // atılacak gücü kalmadı
    Alarm = 13,        // hırsız kasada (döngü)
    Robbed = 14,
    Punch = 15,
    ThiefFainted = 16,
    Closing = 17,      // saat 22:00
    Win = 18,
    Lose = 19,
    Click = 20,
    Move = 21,         // menüde düğmeler arasında gezinme
    BoxOpened = 22,    // güçlendirme kutusu
    UpgradeTaken = 23,
    Meow = 24,
    Shoo = 25,         // "Pışt pışt!"
    CallCat = 26       // "Pısı pısı!"
}
