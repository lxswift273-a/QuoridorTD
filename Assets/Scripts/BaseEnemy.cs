using UnityEngine;
using System.Collections.Generic;
public class BaseEnemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] public float moveSpeed = 10.0f;
    [SerializeField] private GridCreator grid;
    // [SerializeField] private Rigidbody2D rigidBody;
    public int enemyHealth = 100;
    public int _enemyArmor = 50;

    private int pathIndex;

    public Vector2 positionTo;
    public float progress, progressFactor;
    public Tile[] tileWaypoints;
    public void Start()
    {
        // rigidBody= gameObject.AddComponent<Rigidbody2D>();
    }
    public void SpawnOn(List<Tile> tilePath)
    {
        pathIndex = 0;
        tileWaypoints = tilePath.ToArray();
        transform.localPosition = tileWaypoints[pathIndex].transform.localPosition;
        positionTo = tileWaypoints[pathIndex+1].transform.localPosition;
        progress = 0f;
        progressFactor = 0.1f;
        moveSpeed = 3.0f;
    }
    // Update is called once per frame
    private void FixedUpdate()
    {
        if (tileWaypoints != null)
        {
            if (Vector2.Distance(positionTo, transform.position) <= 0.1f)
            {
                pathIndex++;

                if (pathIndex == tileWaypoints.Length)
                {
                    Destroy(gameObject);
                }
                else
                {
                    positionTo = tileWaypoints[pathIndex].transform.localPosition;
                }

            }
            Vector2 direction = (positionTo - (Vector2)transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime);
        }
    }
}
