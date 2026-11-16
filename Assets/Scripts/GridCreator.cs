using UnityEngine;

public class GridCreator : MonoBehaviour
{
    [SerializeField] private int _width, _height;
    [SerializeField] private Tile _tilePrefab;
    [SerializeField] private Transform _cam;

    public Tile[] tiles;
    private void Start()
    {
        GenerateGrid();
    }
    void GenerateGrid()
    {
        tiles = new Tile[_height * _width];
        for (int x=0, i=0; x<_width; x++)
        {
            for (int y=0; y<_height; y++, i++)
            {
                var spawnedTile = tiles[i] = Instantiate(_tilePrefab, new Vector3(x, y), Quaternion.identity);
                spawnedTile.name = $"Tile {x} {y}";

                var isOffset = (x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0);
                spawnedTile.Init(isOffset);

                if (x > 0)
                {
                    Tile.MakeLeftRightNeighbors(tiles[i - _height], spawnedTile);
                }
                if (y > 0)
                {
                    Tile.MakeUpDownNeighbors(tiles[i - 1], spawnedTile);
                }
            }
        }

        _cam.transform.position = new Vector3((float)_width / 2 - 0.5f, (float)_height / 2 - 0.5f, -10);
    }
}
