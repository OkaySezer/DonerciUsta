using UnityEngine;
using UnityEngine.Tilemaps;

// Dükkanı kareli kağıda çevirir: her kare için "yürünebilir mi?" bilgisini tutar.
// Yol bulma (A*) bu bilgiye bakarak çalışır.
public class GridManager : MonoBehaviour
{
    [SerializeField] private Tilemap floor;            // zemin kareleri (yürünebilecek alan)
    [SerializeField] private float checkSize = 0.6f;   // karede engel ararken bakılan kutunun boyu

    private bool[,] walkable;   // [x, y] -> yürünebilir mi?
    private BoundsInt bounds;   // haritanın sınırları (en sol-alt kare ve boyut)

    // Awake, sahnedeki bütün Start'lardan önce çalışır:
    // müşteriler yol sormadan önce harita hazır olur.
    private void Awake()
    {
        Build();
    }

    // Bütün kareleri tek tek gezip haritayı çıkarır
    public void Build()
    {
        bounds = floor.cellBounds;
        walkable = new bool[bounds.size.x, bounds.size.y];

        foreach (Vector3Int cell in bounds.allPositionsWithin)
        {
            // Zemin varsa ve üstünde engel yoksa yürünebilir
            walkable[cell.x - bounds.xMin, cell.y - bounds.yMin] = floor.HasTile(cell) && !HasObstacle(cell);
        }
    }

    // Karenin üstünde duvar, tezgah, masa gibi bir şey var mı?
    private bool HasObstacle(Vector3Int cell)
    {
        Vector2 center = floor.GetCellCenterWorld(cell);
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(center, Vector2.one * checkSize, 0f))
        {
            if (hit.isTrigger) continue; // görünmez alanlar (kapı, bahşiş) yolu kapatmaz

            // Rigidbody'si olanlar (usta, müşteri) hareket eder, onları engel sayma
            if (hit.attachedRigidbody == null) return true;
        }
        return false;
    }

    public bool IsWalkable(Vector3Int cell)
    {
        if (!bounds.Contains(cell)) return false;  // haritanın dışı
        return walkable[cell.x - bounds.xMin, cell.y - bounds.yMin];
    }

    // Dünyadaki bir noktanın hangi karede olduğunu söyler
    public Vector3Int WorldToCell(Vector3 position)
    {
        return floor.WorldToCell(position);
    }

    // Bir karenin ortasının dünyadaki yerini söyler
    public Vector3 CellToWorld(Vector3Int cell)
    {
        return floor.GetCellCenterWorld(cell);
    }

    // Bir noktanın çevresinde (range kadar uzağa kadar) rastgele yürünebilir bir kare bulur.
    // Garson gezinirken nereye gideceğini buradan seçer.
    public bool TryGetRandomWalkable(Vector3 around, float range, out Vector3 position)
    {
        for (int i = 0; i < 20; i++) // 20 deneme: çoğu zaman ilk birkaçında bulur
        {
            Vector3 candidate = around + (Vector3)(Random.insideUnitCircle * range);
            Vector3Int cell = WorldToCell(candidate);
            if (IsWalkable(cell))
            {
                position = CellToWorld(cell);
                return true;
            }
        }
        position = around;
        return false;
    }

    // Grid seçiliyken Scene penceresinde engelli kareleri kırmızı gösterir
    private void OnDrawGizmosSelected()
    {
        if (floor == null) return;
        if (!Application.isPlaying) Build();  // Play kapalıyken de görebilmek için

        foreach (Vector3Int cell in bounds.allPositionsWithin)
        {
            if (!floor.HasTile(cell)) continue;
            Gizmos.color = IsWalkable(cell) ? new Color(0f, 1f, 0f, 0.15f) : new Color(1f, 0f, 0f, 0.45f);
            Gizmos.DrawCube(CellToWorld(cell), Vector3.one * 0.9f);
        }
    }
}
