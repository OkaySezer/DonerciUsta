using System;
using UnityEngine;

// Dükkanın kasası: bugün ne kadar para kazandık?
// Para değişince "Changed" ile haber verir (ileride ekrandaki para yazısı bunu dinleyecek).
public class Wallet : MonoBehaviour
{
    public int Money { get; private set; }

    public event Action<int> Changed;

    public void Add(int amount)
    {
        Money += amount;
        Changed?.Invoke(Money);
        Debug.Log($"Kasa: +{amount} ₺  (toplam {Money} ₺)");
    }
}
