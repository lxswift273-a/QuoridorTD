
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public enum PlacementMode
{
    None,
    Wall,
    Tower
}

public class PlacementManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridCreator grid;
    [SerializeField] private WallManager wallManager;
    [SerializeField] private TowerManager towerManager;
    [SerializeField] private Camera mainCamera;

    [Header("Wall Preview")]
    [SerializeField] private Wall wallPreviewPrefab;

    [Header("Tower Preview")]
    [SerializeField] private GameObject towerPreviewPrefab;

    [SerializeField] private Color validColor = Color.green;
    [SerializeField] private Color invalidColor = Color.red;

    private PlacementMode currentMode = PlacementMode.Wall;

    private WallOrientation currentOrientation =
        WallOrientation.Vertical;

    private Wall wallPreview;
    private GameObject towerPreview;

    private SpriteRenderer towerPreviewRenderer;

    private void Start()
    {
        if (wallPreviewPrefab != null)
        {
            wallPreview = Instantiate(wallPreviewPrefab);
            wallPreview.gameObject.SetActive(false);
        }

        if (towerPreviewPrefab != null)
        {
            towerPreview = Instantiate(towerPreviewPrefab);

            towerPreviewRenderer =
                towerPreview.GetComponentInChildren<SpriteRenderer>();

            towerPreview.SetActive(false);
        }
    }

    private void Update()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            HidePreviews();
            return;
        }

        if (currentMode == PlacementMode.None)
            return;

        Vector3 mouseWorld = GetMouseWorldPosition();

        if (currentMode == PlacementMode.Wall)
        {
            if (Mouse.current != null &&
                Mouse.current.rightButton.wasPressedThisFrame)
            {
                currentOrientation = currentOrientation == WallOrientation.Vertical
                    ? WallOrientation.Horizontal
                    : WallOrientation.Vertical;
            }

            UpdateWallPreview(mouseWorld);

            if (Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                PlaceWall(mouseWorld);
            }
        }
        else if (currentMode == PlacementMode.Tower)
        {
            UpdateTowerPreview(mouseWorld);

            if (Mouse.current.leftButton.wasPressedThisFrame)
                PlaceTower(mouseWorld);
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            -mainCamera.transform.position.z
        );

        return mainCamera.ScreenToWorldPoint(screenPosition);
    }

    public void SetWallMode()
    {
        currentMode = PlacementMode.Wall;
        HidePreviews();
    }

    public void SetTowerMode()
    {
        currentMode = PlacementMode.Tower;
        HidePreviews();
    }

    public void CancelPlacement()
    {
        currentMode = PlacementMode.None;
        HidePreviews();
    }

    public void SetVerticalWall()
    {
        currentOrientation = WallOrientation.Vertical;
    }

    public void SetHorizontalWall()
    {
        currentOrientation = WallOrientation.Horizontal;
    }

    // CHANGED: Calculate single-edge anchor
    Vector2Int GetWallAnchor(Vector3 mouseWorld)
    {
        return new Vector2Int(
            currentOrientation == WallOrientation.Vertical
                ? Mathf.FloorToInt(mouseWorld.x)
                : Mathf.RoundToInt(mouseWorld.x),

            currentOrientation == WallOrientation.Horizontal
                ? Mathf.FloorToInt(mouseWorld.y)
                : Mathf.RoundToInt(mouseWorld.y)
        );
    }

    void UpdateWallPreview(Vector3 mouseWorld)
    {
        if (wallPreview == null)
            return;

        Vector2Int anchor = GetWallAnchor(mouseWorld);

        bool valid = wallManager.CanPlaceWall(
            anchor.x,
            anchor.y,
            currentOrientation
        );

        // CHANGED: Center on one shared edge
        Vector3 position =
            currentOrientation == WallOrientation.Vertical
            ? new Vector3(anchor.x + 0.5f, anchor.y, 0)
            : new Vector3(anchor.x, anchor.y + 0.5f, 0);

        wallPreview.transform.position = position;

        wallPreview.transform.rotation =
            currentOrientation == WallOrientation.Vertical
            ? Quaternion.identity
            : Quaternion.Euler(0, 0, 90);

        wallPreview.SetPreview(valid);
        wallPreview.gameObject.SetActive(true);
    }

    void PlaceWall(Vector3 mouseWorld)
    {
        Vector2Int anchor = GetWallAnchor(mouseWorld);

        wallManager.PlaceWall(
            anchor.x,
            anchor.y,
            currentOrientation
        );
    }

    Vector2Int GetTowerCorner(Vector3 mouseWorld)
    {
        return new Vector2Int(
            Mathf.RoundToInt(mouseWorld.x + 0.5f),
            Mathf.RoundToInt(mouseWorld.y + 0.5f)
        );
    }

    void UpdateTowerPreview(Vector3 mouseWorld)
    {
        if (towerPreview == null)
            return;

        Vector2Int corner = GetTowerCorner(mouseWorld);

        bool valid = towerManager.CanPlaceTower(corner);

        towerPreview.transform.position = new Vector3(
            corner.x - 0.5f,
            corner.y - 0.5f,
            0
        );

        if (towerPreviewRenderer != null)
        {
            towerPreviewRenderer.color =
                valid ? validColor : invalidColor;
        }

        towerPreview.SetActive(true);
    }

    void PlaceTower(Vector3 mouseWorld)
    {
        Vector2Int corner = GetTowerCorner(mouseWorld);
        towerManager.PlaceTower(corner);
    }

    void HidePreviews()
    {
        if (wallPreview != null)
            wallPreview.gameObject.SetActive(false);

        if (towerPreview != null)
            towerPreview.SetActive(false);
    }
}
