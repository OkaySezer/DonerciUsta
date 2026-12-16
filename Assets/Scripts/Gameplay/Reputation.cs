using System;
using UnityEngine;

// Dükkanın itibarı (yıldız). Sinirlenip ödemeden giden her müşteri bir yıldız götürür.
// Yıldız değişince "Changed" ile haber verir (ekrandaki yıldızlar ve oyun yöneticisi dinler).
public class Reputation : MonoBehaviour
{
    public int Stars { get; private set; }

    public event Action<int> Changed;

    public void ResetStars(int stars)
    {
        Stars = stars;
        Changed?.Invoke(Stars);
    }

    public void LoseStar()
    {
        if (Stars <= 0) return;
        Stars--;
        Debug.Log($"İtibar: -1 yıldız  (kalan {Stars})");
        Changed?.Invoke(Stars);
    }
}
