using System.Collections.Generic;
using UnityEngine;

// A* yol bulucu.
// GridManager'ın "yürünebilir / engel" haritasını kullanarak
// iki nokta arasındaki EN KISA yürünebilir yolu bulur.
[RequireComponent(typeof(GridManager))]
public class AStarPathfinder : MonoBehaviour
{
    [Header("Test: iki nesne bağla, yol Scene'de çizilsin")]
    [SerializeField] private Transform testStart;
    [SerializeField] private Transform testGoal;

    private GridManager grid;

    // Bir kareden gidilebilecek 4 komşu: yukarı, aşağı, sol, sağ.
    private static readonly Vector3Int[] Directions =
    {
        Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right
    };

    // Aramadaki her kare için tuttuğumuz bilgi.
    private class Node
    {
        public Vector3Int cell;   // hangi kare
        public int g;             // başlangıçtan buraya kaç adımda geldik (kesin)
        public int h;             // buradan hedefe tahmini kaç adım (tahmin)
        public int F => g + h;    // toplam puan: küçük olan daha umut verici
        public Node parent;       // buraya hangi kareden geldik (yolu geri sarmak için)
    }

    private void Awake()
    {
        grid = GetComponent<GridManager>();
    }

    // Bu noktada durulabilir mi? (duvar, masa, tezgah değilse evet)
    public bool IsWalkable(Vector3 world)
    {
        return grid.IsWalkable(grid.WorldToCell(world));
    }

    // Nokta bir engelin içindeyse yanındaki en yakın boş karenin ortasını verir, değilse noktanın kendisini.
    public Vector3 NearestWalkable(Vector3 world)
    {
        Vector3Int center = grid.WorldToCell(world);
        if (grid.IsWalkable(center)) return world;

        Vector3 best = world;
        float bestDistance = Mathf.Infinity;
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector3Int cell = center + new Vector3Int(x, y, 0);
                if (!grid.IsWalkable(cell)) continue;
                float distance = Vector2.Distance(world, grid.CellToWorld(cell));
                if (distance >= bestDistance) continue;
                best = grid.CellToWorld(cell);
                bestDistance = distance;
            }
        }
        return best;
    }

    // Dünya konumları alır, yolu dünya konumları listesi olarak döner.
    // Yol yoksa null döner.
    public List<Vector3> FindPath(Vector3 startWorld, Vector3 goalWorld)
    {
        if (grid == null) grid = GetComponent<GridManager>();

        Vector3Int start = grid.WorldToCell(startWorld);
        Vector3Int goal = grid.WorldToCell(goalWorld);

        // Hedef engelse oraya hiç gidilemez, boşuna arama.
        if (!grid.IsWalkable(goal)) return null;

        List<Node> open = new List<Node>();                              // bakılacaklar
        HashSet<Vector3Int> closed = new HashSet<Vector3Int>();          // bakılmışlar
        Dictionary<Vector3Int, Node> nodes = new Dictionary<Vector3Int, Node>(); // kareden Node'a

        Node first = new Node { cell = start, g = 0, h = Distance(start, goal) };
        open.Add(first);
        nodes[start] = first;

        while (open.Count > 0)
        {
            // 1) Açık listeden F puanı en düşük kareyi seç (eşitse hedefe daha yakın olanı).
            Node current = open[0];
            foreach (Node n in open)
            {
                if (n.F < current.F || (n.F == current.F && n.h < current.h))
                    current = n;
            }

            // 2) Hedefe vardıysak yolu geri sararak döndür.
            if (current.cell == goal) return BuildPath(current);

            // 3) Bu kareye bakıldı, kapalı listeye taşı.
            open.Remove(current);
            closed.Add(current.cell);

            // 4) 4 komşusuna bak.
            foreach (Vector3Int dir in Directions)
            {
                Vector3Int next = current.cell + dir;

                // Daha önce bakıldıysa ya da engelse atla.
                if (closed.Contains(next) || !grid.IsWalkable(next)) continue;

                int newG = current.g + 1; // her adım 1 maliyet

                if (nodes.TryGetValue(next, out Node node))
                {
                    // Bu kareyi zaten görmüştük: bu sefer daha kısa yoldan geldiysek güncelle.
                    if (newG < node.g)
                    {
                        node.g = newG;
                        node.parent = current;
                    }
                }
                else
                {
                    // İlk defa görüyoruz: açık listeye ekle.
                    node = new Node { cell = next, g = newG, h = Distance(next, goal), parent = current };
                    nodes[next] = node;
                    open.Add(node);
                }
            }
        }

        return null; // açık liste bitti, hedefe ulaşan yol yok
    }

    // Manhattan mesafesi: çapraz gidemediğimiz için |dx| + |dy| adım.
    private static int Distance(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    // Hedeften başlayıp "parent" zincirini geri takip ederek yolu oluşturur.
    private List<Vector3> BuildPath(Node end)
    {
        List<Vector3> path = new List<Vector3>();
        for (Node n = end; n != null; n = n.parent)
            path.Add(grid.CellToWorld(n.cell));

        path.Reverse(); // hedef→başlangıç sırasını başlangıç→hedef yap
        return path;
    }

    // Test nesneleri bağlıysa bulunan yolu Scene'de mavi çizgiyle gösterir.
    private void OnDrawGizmos()
    {
        if (testStart == null || testGoal == null) return;

        if (grid == null) grid = GetComponent<GridManager>();
        if (!Application.isPlaying) grid.Build(); // edit modunda haritayı tazele

        List<Vector3> path = FindPath(testStart.position, testGoal.position);
        if (path == null)
        {
            Gizmos.color = Color.red; // yol yok: kırmızı düz çizgi
            Gizmos.DrawLine(testStart.position, testGoal.position);
            return;
        }

        Gizmos.color = Color.cyan;
        for (int i = 0; i < path.Count - 1; i++)
            Gizmos.DrawLine(path[i], path[i + 1]);
        foreach (Vector3 p in path)
            Gizmos.DrawSphere(p, 0.1f);
    }
}
