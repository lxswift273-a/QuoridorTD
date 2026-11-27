
using UnityEngine;
using System.Collections.Generic;

public class WallManager : MonoBehaviour
{
    [SerializeField] private GridCreator grid;
    [SerializeField] private Wall wallPrefab;

    private HashSet<ulong> blockedEdges = new HashSet<ulong>();
    private List<Wall> placedWalls = new List<Wall>();

    private ulong GetEdgeKey(Tile a, Tile b)
    {
        int indexA = a.GridX * grid.Height + a.GridY;
        int indexB = b.GridX * grid.Height + b.GridY;

        uint low = (uint)Mathf.Min(indexA, indexB);
        uint high = (uint)Mathf.Max(indexA, indexB);

        return ((ulong)low << 32) | high;
    }

    public bool IsBlocked(Tile a, Tile b)
    {
        if (a == null || b == null)
            return true;

        return blockedEdges.Contains(GetEdgeKey(a, b));
    }

    // CHANGED: Retrieve only one pair of neighboring tiles
    bool GetWallEdge(
        int x,
        int y,
        WallOrientation orientation,
        out Tile a,
        out Tile b)
    {
        a = null;
        b = null;

        if (orientation == WallOrientation.Vertical)
        {
            // Blocks horizontal movement
            a = grid.GetTile(x, y);
            b = grid.GetTile(x + 1, y);
        }
        else
        {
            // Blocks vertical movement
            a = grid.GetTile(x, y);
            b = grid.GetTile(x, y + 1);
        }

        return a != null && b != null;
    }

    public bool CanPlaceWall(
        int x,
        int y,
        WallOrientation orientation)
    {
        if (!GetWallEdge(x, y, orientation, out Tile a, out Tile b))
            return false;

        ulong key = GetEdgeKey(a, b);

        if (blockedEdges.Contains(key))
            return false;

        // Temporarily block the edge
        blockedEdges.Add(key);

        bool valid = grid.HasValidPath();

        // Restore original state
        blockedEdges.Remove(key);

        return valid;
    }

    // CHANGED: Place one wall segment
    public bool PlaceWall(
        int x,
        int y,
        WallOrientation orientation)
    {
        if (!CanPlaceWall(x, y, orientation))
            return false;

        GetWallEdge(x, y, orientation, out Tile a, out Tile b);

        ulong key = GetEdgeKey(a, b);

        blockedEdges.Add(key);

        Vector3 position;

        Quaternion rotation;

        if (orientation == WallOrientation.Vertical)
        {
            position = new Vector3(x + 0.5f, y, 0);
            rotation = Quaternion.identity;
        }
        else
        {
            position = new Vector3(x, y + 0.5f, 0);
            rotation = Quaternion.Euler(0, 0, 90);
        }

        Wall wall = Instantiate(
            wallPrefab,
            position,
            rotation
        );

        wall.Initialize(orientation, a, b);
        wall.SetPlaced(true);

        placedWalls.Add(wall);

        grid.FindPaths();

        return true;
    }

    // CHANGED: Remove one wall segment
    public void RemoveWall(Wall wall)
    {
        if (wall == null || !placedWalls.Contains(wall))
            return;

        blockedEdges.Remove(
            GetEdgeKey(wall.tileA, wall.tileB));

        placedWalls.Remove(wall);

        Destroy(wall.gameObject);

        grid.FindPaths();
    }
}
