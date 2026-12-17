using System.Collections.Generic;
using UnityEngine;

// Günden güne taşınan bilgiler: biriken para ve alınan güçlendirmeler.
// Wallet SADECE bugünün kazancıdır ve her gün sıfırdan başlar; burası ise "kumbara".
//
// static: sahne yeniden yüklenince silinmez, o yüzden yeni güne geçince kaybolmaz.
public static class PlayerProgress
{
    private static readonly Dictionary<string, int> levels = new Dictionary<string, int>(); // güçlendirme adı → seviye

    public static int Savings { get; private set; } // biriken para

    // Para ve seviyeleri sıfırla: oyuna baştan başlanınca ve Play'e her basışta çalışır.
    // (static değerler Editor'de kendiliğinden sıfırlanmıyor.)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Savings = 0;
        levels.Clear();
    }

    // Gün kazanılınca o günün parası kumbaraya girer.
    public static void AddSavings(int amount)
    {
        Savings += amount;
    }

    public static int GetLevel(Upgrade upgrade)
    {
        return levels.TryGetValue(upgrade.name, out int level) ? level : 0;
    }

    // Bugüne kadar alınan bütün seviyelerin toplamı (kutunun fiyatı buna göre artar).
    public static int TotalLevels
    {
        get
        {
            int total = 0;
            foreach (int level in levels.Values) total += level;
            return total;
        }
    }

    // Parası yetiyorsa harca. Harcanabildiyse true döner.
    public static bool TrySpend(int amount)
    {
        if (Savings < amount) return false;
        Savings -= amount;
        return true;
    }

    public static void AddLevel(Upgrade upgrade)
    {
        levels[upgrade.name] = GetLevel(upgrade) + 1;
        Debug.Log($"{upgrade.DisplayName} seviye {GetLevel(upgrade)} oldu.");
    }
}
