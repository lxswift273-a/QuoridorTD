using UnityEngine;
public enum WallOrientation
{
    Vertical,
    Horizontal
}

public class Wall : MonoBehaviour
{
    [SerializeField] private SpriteRenderer wallRenderer;
    [SerializeField] private Color validColor = Color.green;
    [SerializeField] private Color invalidColor = Color.red;

    public WallOrientation Orientation { get; private set; }

    public Tile tileA;
    public Tile tileB;

    public bool IsPlaced { get; private set; }

    public void Initialize(WallOrientation orientation, Tile a, Tile b)
    {
        Orientation = orientation;
        tileA = a;
        tileB = b;
    }

    public void SetPreview(bool valid)
    {
        if (wallRenderer != null)
            wallRenderer.color = valid ? validColor : invalidColor;
    }

    public void SetPlaced(bool placed)
    {
        IsPlaced = placed;
    }
}