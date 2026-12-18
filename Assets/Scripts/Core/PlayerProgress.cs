using System;
using System.Collections.Generic;
using UnityEngine;

// Günden güne taşınan bilgiler: biriken para ve alınan güçlendirmeler.
// Wallet SADECE bugünün kazancıdır ve her gün sıfırdan başlar; burası ise "kumbara".
//
// static: sahne yeniden yüklenince silinmez, o yüzden yeni güne geçince kaybolmaz.
// Oyun kapanınca da kaybolmasın diye Save ile bilgisayara yazılır ("Devam Et" bunu okur).
public static class PlayerProgress
{
    private static readonly Dictionary<string, int> levels = new Dictionary<string, int>(); // güçlendirme adı → seviye

    public static int Savings { get; private set; } // biriken para

    // Kayıt dosyasına yazılan bilgiler. (JSON sözlük yazamadığı için adlar ve seviyeler iki ayrı liste.)
    [Serializable]
    private class SaveData
    {
        public int day;
        public int savings;
        public List<string> upgradeNames = new List<string>();
        public List<int> upgradeLevels = new List<int>();
    }

    private const string SaveKey = "kayit";

    // Kayıtlı oyunun günü. Kayıt yoksa 0.
    public static int SavedDay => ReadSave()?.day ?? 0;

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

    // ---------- Kayıt ----------

    // nextDay: "Devam Et" denince hangi günden başlanacak.
    public static void Save(int nextDay)
    {
        SaveData data = new SaveData { day = nextDay, savings = Savings };
        foreach (KeyValuePair<string, int> pair in levels)
        {
            data.upgradeNames.Add(pair.Key);
            data.upgradeLevels.Add(pair.Value);
        }
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    // Kayıttaki parayı ve güçlendirmeleri geri yükle, kaldığı günü döndür (kayıt yoksa 0).
    public static int Load()
    {
        SaveData data = ReadSave();
        if (data == null) return 0;

        Reset();
        Savings = data.savings;
        for (int i = 0; i < data.upgradeNames.Count; i++) levels[data.upgradeNames[i]] = data.upgradeLevels[i];
        return data.day;
    }

    // Oyun bitince (son gün kazanılınca) devam edilecek bir şey kalmaz.
    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }

    private static SaveData ReadSave()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");
        return json == "" ? null : JsonUtility.FromJson<SaveData>(json);
    }
}
