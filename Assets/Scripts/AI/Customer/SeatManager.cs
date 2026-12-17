using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random; // System'in de Random'ı var, Unity'ninkini kullan

// "Kat görevlisi": dükkandaki bütün sandalyeleri bilir,
// gelen müşteriye boş bir sandalye verir ve onu ayırır.
public class SeatManager : MonoBehaviour
{
    private readonly List<Seat> seats = new List<Seat>();

    private void Awake()
    {
        // Oyun başında sahnedeki bütün sandalyeleri BİR KERE bul ve listeye yaz.
        // Yeni masa eklenirse kod değişmeden otomatik listeye girer.
        seats.AddRange(FindObjectsByType<Seat>(FindObjectsSortMode.None));
        foreach (Seat s in seats) s.DirtyChanged += OnSeatDirtyChanged;
    }

    private void OnDestroy()
    {
        foreach (Seat s in seats) s.DirtyChanged -= OnSeatDirtyChanged;
    }

    public event Action DirtyChanged; // kirli tabak sayısı değişince
    private void OnSeatDirtyChanged(Seat seat) { DirtyChanged?.Invoke(); }

    // Dükkanda kaç kirli tabak var?
    public int DirtyCount
    {
        get
        {
            int count = 0;
            foreach (Seat s in seats)
                if (s.IsDirty) count++;
            return count;
        }
    }

    public int FreeCount
    {
        get
        {
            int count = 0;
            foreach (Seat s in seats)
                if (s.IsFree) count++;
            return count;
        }
    }

    // Boş sandalyelerden rastgele birini seç, ayır ve ver. Hiç boş yoksa null.
    public Seat ReserveFreeSeat()
    {
        List<Seat> free = new List<Seat>();
        foreach (Seat s in seats)
            if (s.IsFree) free.Add(s);

        if (free.Count == 0) return null;

        Seat chosen = free[Random.Range(0, free.Count)]; // rastgele: müşteriler dükkana dağılsın
        chosen.Reserve(); // hemen ayır ki başka müşteri aynı sandalyeyi almasın
        return chosen;
    }
}
