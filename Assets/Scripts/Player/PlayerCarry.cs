using System;
using System.Collections.Generic;
using UnityEngine;

// Ustanın elindeki malzemelerin listesi.
public class PlayerCarry : MonoBehaviour
{
    private readonly List<Ingredient> items = new List<Ingredient>();

    public IReadOnlyList<Ingredient> Items => items;  // başkaları listeyi okuyabilir ama değiştiremez

    public event Action Changed;  // "elimdekiler değişti!" haberi

    // Bu malzeme elinde var mı?
    public bool Has(Ingredient ingredient)
    {
        return items.Contains(ingredient);
    }

    public void Add(Ingredient ingredient)
    {
        if (Has(ingredient)) return;  // aynısından zaten var

        items.Add(ingredient);
        Changed?.Invoke();  // dinleyen varsa haber ver
    }

    // Elindeki her şeyi bırak (çöpe atınca)
    public void Clear()
    {
        items.Clear();
        Changed?.Invoke();
    }
}
