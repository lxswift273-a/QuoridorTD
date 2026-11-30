using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color _baseColor, _offsetColor;
    [SerializeField] private SpriteRenderer _renderer;
    public Tile up, down, left, right, nextPath;
    int distance;


    // NEW: Grid coordinates
    public int GridX { get; private set; }
    public int GridY { get; private set; }

    public void Init(bool isOffset, int x, int y)
    {
        GridX = x;
        GridY = y;
        _renderer.color = isOffset ? _offsetColor : _baseColor;
    }

    public static void MakeUpDownNeighbors(Tile up, Tile down)
    {
        down.up = up;
        up.down = down;
    }
    public static void MakeLeftRightNeighbors(Tile left, Tile right)
    {
        left.right = right;
        right.left = left;
    }
    public void ClearPath()
    {
        distance = int.MaxValue;
        nextPath = null;
    }
    public void BecomeDestination()
    {
        distance = 0;
        nextPath = null;
    }
    public bool HasPath => distance != int.MaxValue;

    private void GrowNextPath  (Tile neighbor)
    {
        if (neighbor == null || neighbor.HasPath)
        {
            return;
        }
        neighbor.distance = distance + 1;
        neighbor.nextPath = this;
    }

    public Tile GrowNextPathPublic(Tile neighbor)
    {
        if (!HasPath || neighbor == null || neighbor.HasPath)
        {
            return null;
        }
        neighbor.distance = distance + 1;
        neighbor.nextPath = this;
        return neighbor;
    }
    public Tile GrowPathUp() => GrowNextPathPublic(up);
    public Tile GrowPathDown() => GrowNextPathPublic(down);
    public Tile GrowPathLeft() => GrowNextPathPublic(left);
    public Tile GrowPathRight() => GrowNextPathPublic(right);

}
