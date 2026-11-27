
using UnityEngine;
using System.Collections.Generic;

public class TowerManager : MonoBehaviour
{
    [SerializeField] private GridCreator grid;
    [SerializeField] private GameObject towerPrefab;

    private HashSet<Vector2Int> occupiedCorners =
        new HashSet<Vector2Int>();

    private List<GameObject> placedTowers =
        new List<GameObject>();

    // NEW: Validate corner coordinates
    public bool CanPlaceTower(Vector2Int corner)
    {
        if (corner.x < 0 || corner.x > grid.Width ||
            corner.y < 0 || corner.y > grid.Height)
            return false;

        return !occupiedCorners.Contains(corner);
    }

    // NEW: Place tower at grid intersection
    public bool PlaceTower(Vector2Int corner)
    {
        if (!CanPlaceTower(corner))
            return false;

        Vector3 position = new Vector3(
            corner.x - 0.5f,
            corner.y - 0.5f,
            0
        );

        GameObject tower = Instantiate(
            towerPrefab,
            position,
            Quaternion.identity
        );

        occupiedCorners.Add(corner);
        placedTowers.Add(tower);

        return true;
    }

    // NEW: Remove tower
    public void RemoveTower(Vector2Int corner, GameObject tower)
    {
        if (!occupiedCorners.Remove(corner))
            return;

        placedTowers.Remove(tower);

        Destroy(tower);
    }
}
