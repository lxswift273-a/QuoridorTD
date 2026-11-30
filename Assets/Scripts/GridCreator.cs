using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class GridCreator : MonoBehaviour
{
    [SerializeField] private int _width, _height;
    [SerializeField] private Tile _tilePrefab;
    [SerializeField] private Transform _cam;
    [SerializeField] private WallManager wallManager;

    [SerializeField] private BaseEnemy _enemyPrefab;

    public List<Tile> tileWayPoints = new List<Tile>();

    public bool startSpawn = false;
    BaseEnemy testEnemy;
    Queue<Tile> searchFrontier = new Queue<Tile>();
    public Tile[] tiles;
    public int Width => _width;
    public int Height => _height;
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
                var spawnedTile = tiles[i] = Instantiate(_tilePrefab, new Vector2(x, y), Quaternion.identity);
                spawnedTile.name = $"Tile {x} {y}";

                var isOffset = (x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0);
                spawnedTile.Init(isOffset, x, y);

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
        FindPaths();
        GetEnemyGridPath();
        _cam.transform.position = new Vector3((float)_width / 2 - 0.5f, (float)_height / 2 - 0.5f, -10);

    }

    public Tile GetTile(int x, int y)
    {
        if (x < 0 || x >= _width ||
            y < 0 || y >= _height)
            return null;
        return tiles[x * _height + y];
    }

    public Tile StartTile => GetTile(0, _height - 1);
    public Tile EndTile => GetTile(_width - 1, 0);

    // CHANGED: Pathfinding respects walls
    public void FindPaths()
    {
        foreach (Tile tile in tiles)
            tile.ClearPath();

        searchFrontier.Clear();

        Tile start = StartTile;

        start.BecomeDestination();
        searchFrontier.Enqueue(start);

        while (searchFrontier.Count > 0)
        {
            Tile current = searchFrontier.Dequeue();

            CheckPath(current, current.up);
            CheckPath(current, current.right);
            CheckPath(current, current.down);
            CheckPath(current, current.left);
        }
    }
    void CheckPath(Tile current, Tile neighbor)
    {
        if (neighbor == null || neighbor.HasPath || wallManager.IsBlocked(current, neighbor))
            return;

        Tile next = current.GrowNextPathPublic(neighbor);

        if (next != null)
            searchFrontier.Enqueue(next);
    }
    public bool HasValidPath()
    {
        Tile start = StartTile;
        Tile destination = EndTile;

        if (start == null || destination == null)
            return false;

        Queue<Tile> queue = new Queue<Tile>();
        HashSet<Tile> visited = new HashSet<Tile>(); // Hash Set was recommdended to use due to quick query/lookup without "searching" through array

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Tile current = queue.Dequeue();

            if (current == destination)
                return true;

            CheckNeighbor(current, current.up, queue, visited);
            CheckNeighbor(current, current.down, queue, visited);
            CheckNeighbor(current, current.left, queue, visited);
            CheckNeighbor(current, current.right, queue, visited);
        }

        return false;
    }

    public List<Tile> GetEnemyGridPath()
    {
        Tile start = StartTile;
        Tile destination = EndTile;

        if (start == null || destination == null)
            return null;

        Queue<Tile> queue = new Queue<Tile>();
        HashSet<Tile> visited = new HashSet<Tile>(); // Hash Set was recommdended to use due to quick query/lookup without "searching" through array
        List<Tile> pathList = new List<Tile>();

        var parentTile = new Dictionary<Tile, Tile>();

        parentTile[start] = start;

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Tile current = queue.Dequeue();

            if (current == destination)
                return BuildPathFromDictionary(parentTile, start, destination);

            CheckNeighbor(current, current.up, queue, visited, parentTile);
            CheckNeighbor(current, current.down, queue, visited, parentTile);
            CheckNeighbor(current, current.left, queue, visited, parentTile);
            CheckNeighbor(current, current.right, queue, visited, parentTile);
        }

        return null;
    }
    void CheckNeighbor( Tile current, Tile neighbor, Queue<Tile> queue, HashSet<Tile> visited, Dictionary<Tile,Tile> parent)
    {
        if (neighbor == null || visited.Contains(neighbor) || wallManager.IsBlocked(current, neighbor))
            return;
        if (!parent.ContainsKey(neighbor))
        {
            parent[neighbor] = current;
        }
        visited.Add(neighbor);
        queue.Enqueue(neighbor);
    }

    private List<Tile> BuildPathFromDictionary(Dictionary<Tile,Tile> parentTiles, Tile startTile, Tile endTile)
    {

        var tilePath = new List<Tile>();
        Tile current = endTile;
        while (current != startTile)
        {
            tilePath.Add(current);
            current = parentTiles[current];
        }

        tilePath.Add(startTile);
        tilePath.Reverse();

        Debug.Log(tilePath + "Is the tile path");

        foreach (var tileHop in tilePath)
        {
            Debug.Log(tileHop.transform.localPosition);
        }
        return tilePath;
    }

    void CheckNeighbor(Tile current, Tile neighbor, Queue<Tile> queue, HashSet<Tile> visited)
    {
        if (neighbor == null || visited.Contains(neighbor) || wallManager.IsBlocked(current, neighbor))
            return;

        visited.Add(neighbor);
        queue.Enqueue(neighbor);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            testEnemy = Instantiate(_enemyPrefab, EndTile.transform.position, Quaternion.identity);
            testEnemy.SpawnOn(GetEnemyGridPath());
            startSpawn = true;
        }
    }
}
