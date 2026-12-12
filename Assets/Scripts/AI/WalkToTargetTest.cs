using UnityEngine;

// GEÇİCİ TEST: Oyun başlayınca bu karakteri "target" noktasına yürütür.
// Sandalye sistemi (SeatManager) gelince silinecek.
[RequireComponent(typeof(PathFollower))]
public class WalkToTargetTest : MonoBehaviour
{
    [SerializeField] private AStarPathfinder pathfinder; // yol bulucu (Grid üzerinde)
    [SerializeField] private Transform target;           // nereye gidilecek

    private void Start()
    {
        PathFollower follower = GetComponent<PathFollower>();
        follower.Arrived += () => Debug.Log(name + " hedefe vardı.");

        // 1) A*'a sor: buradan hedefe yol ne?  2) Yolu takipçiye ver.
        follower.Follow(pathfinder.FindPath(transform.position, target.position));
    }
}
