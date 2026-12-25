using System;
using System.Collections.Generic;
using UnityEngine;

// Bir iş gününün (level'ın) ayar kartı: ne kadar sürer, hedef ne, kaç yıldızla başlanır?
// Gün 2'yi zorlaştırmak için kod değil, yeni bir kart yeterli.
[CreateAssetMenu(menuName = "DonerciUsta/Day Config")]
public class DayConfig : ScriptableObject
{
    [SerializeField] private string displayName = "Gün 1";
    [SerializeField] private float duration = 180f;  // gerçek saniye olarak gün uzunluğu
    [SerializeField] private int openHour = 10;      // dükkan açılış saati (ekranda)
    [SerializeField] private int closeHour = 22;     // kapanış saati (ekranda)
    [SerializeField] private int moneyGoal = 500;    // günü geçmek için gereken kazanç
    [SerializeField] private int startStars = 5;     // başlangıç itibarı

    [SerializeField] private float thiefInterval = 0f; // kaç saniyede bir hırsız gelir (0 = bu gün gelmez)

    [SerializeField] private float catInterval = 0f;   // kaç saniyede bir kedi gelir (0 = bu gün gelmez)

    [Header("Müşteriler")]
    [SerializeField] private float minCustomerDelay = 6f;   // iki müşteri arası en az kaç saniye
    [SerializeField] private float maxCustomerDelay = 10f;  // iki müşteri arası en çok kaç saniye
    [SerializeField, Range(0.3f, 1.5f)]
    private float patienceMultiplier = 1f;                  // müşteriler ne kadar sabırlı (0.8 = %20 daha sabırsız)

    [Header("Ekstralar (marul, domates, soğan)")]
    [SerializeField] private Ingredient[] extras = new Ingredient[0]; // bugün dükkanda olan ekstralar
    [SerializeField, Range(0f, 1f)]
    private float extraChance = 0.5f;                       // müşterinin her birini isteme ihtimali

    [Header("Gün sonu hesabı")]
    [SerializeField] private int rent = 100;                // dükkan kirası
    [SerializeField] private int waiterWage = 100;          // garsonun maaşı
    [SerializeField, Range(0f, 1f)]
    private float ingredientShare = 0.2f;                   // kazancın ne kadarı malzemeye gider (0.2 = %20)
    [SerializeField] private int cleanBonus = 50;           // kirli tabak bırakmadan kapatma ödülü

    public string DisplayName => displayName;
    public float Duration => duration;
    public int OpenHour => openHour;
    public int CloseHour => closeHour;
    public int MoneyGoal => moneyGoal;
    public int StartStars => startStars;
    public float ThiefInterval => thiefInterval;
    public float CatInterval => catInterval;
    public float MinCustomerDelay => minCustomerDelay;
    public float MaxCustomerDelay => maxCustomerDelay;
    public int Rent => rent;
    public int WaiterWage => waiterWage;
    public float IngredientShare => ingredientShare;
    public int CleanBonus => cleanBonus;
    public IReadOnlyList<Ingredient> Extras => extras;
    public float ExtraChance => extraChance;
    public bool HasExtra(Ingredient ingredient) => Array.IndexOf(extras, ingredient) >= 0;
    public float PatienceMultiplier => patienceMultiplier;
}
