using UnityEngine;

// Her sandalyenin üstünde durur: "Ben bir sandalyeyim, boş muyum dolu muyum?"
public class Seat : MonoBehaviour
{
    private bool reserved; // bir müşteri bu sandalyeyi ayırdı mı?

    public bool IsFree => !reserved;

    // Oturan müşteri masaya bakmalı: masa (parent) sağımdaysa sağa bakarım.
    public bool FacesRight => transform.parent != null && transform.parent.position.x > transform.position.x;

    public void Reserve() { reserved = true; }   // müşteri yola çıkınca
    public void Release() { reserved = false; }  // müşteri kalkıp gidince

    // Scene'de küçük daire: yeşil = boş, kırmızı = dolu.
    private void OnDrawGizmos()
    {
        Gizmos.color = IsFree ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
    }
}
