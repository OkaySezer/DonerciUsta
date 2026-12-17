using UnityEngine;

// Gün sonu hesabı: ne kazandık, ne harcadık, kumbaraya ne kaldı?
// Giderlerin miktarı gün kartında (DayConfig) yazar.
public class DayReport
{
    public int Earned { get; }       // bugünkü satışlar ve bahşişler
    public int Ingredients { get; }  // et, lavaş, ayran parası
    public int Rent { get; }         // dükkan kirası
    public int Wage { get; }         // garsonun maaşı
    public int CleanBonus { get; }   // dükkanı tertemiz kapatma ödülü (yoksa 0)

    // Kumbaraya giren para. Giderler kazancı geçse bile borca girmeyiz.
    public int Net => Mathf.Max(0, Earned - Ingredients - Rent - Wage + CleanBonus);

    public DayReport(DayConfig day, int earned, bool isClean)
    {
        Earned = earned;
        Ingredients = Mathf.RoundToInt(earned * day.IngredientShare); // çok satan çok malzeme harcar
        Rent = day.Rent;
        Wage = day.WaiterWage;
        CleanBonus = isClean ? day.CleanBonus : 0;
    }
}
