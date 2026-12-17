using System;
using UnityEngine;

// Her sandalyenin üstünde durur: "Ben bir sandalyeyim, boş muyum dolu muyum, önümdeki tabak kirli mi?"
public class Seat : MonoBehaviour
{
    private bool reserved; // bir müşteri bu sandalyeyi ayırdı mı?

    public Table Table { get; private set; }  // hangi masanın sandalyesiyim?
    public bool IsDirty { get; private set; } // önceki müşterinin kirli tabağı duruyor mu?

    // Oturulabilir mi? Kimse ayırmamış VE önü temiz olmalı.
    public bool IsFree => !reserved && !IsDirty;

    // Kirlenince ya da temizlenince haber verir (masa tabağı gösterip gizler).
    public event Action<Seat> DirtyChanged;

    // Oturan müşteri masaya bakmalı: masa (parent) sağımdaysa sağa bakarım.
    public bool FacesRight => transform.parent != null && transform.parent.position.x > transform.position.x;

    private void Awake() { Table = GetComponentInParent<Table>(); }

    public void Reserve() { reserved = true; }   // müşteri yola çıkınca
    public void Release() { reserved = false; }  // müşteri kalkıp gidince

    public void MakeDirty() { SetDirty(true); }  // müşteri yemeğini bitirip kalkınca
    public void Clean()     { SetDirty(false); } // masa temizlenince

    private void SetDirty(bool dirty)
    {
        if (IsDirty == dirty) return;
        IsDirty = dirty;
        DirtyChanged?.Invoke(this);
    }

    // Scene'de küçük daire: yeşil = boş, kırmızı = dolu ya da kirli.
    private void OnDrawGizmos()
    {
        Gizmos.color = IsFree ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
    }
}
