using UnityEngine;
public enum TowerType
{
    Arrow,
    Cannon,
    Lightning,
    Ice
}

public class Tower : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private float towerRange;
    [SerializeField] private float towerDamage;
    [SerializeField] private float towerSpeed;
    [SerializeField] private bool hasSplashDamage;
    [SerializeField] private float towerSplashRange;
    [SerializeField] private float towerSplashDamage;
    [SerializeField] private int towerChainAttackAmount;
    [SerializeField] private int towerSpeedSlow;
    [SerializeField] private int towerUpgradeLevel;

    [SerializeField] private GameObject towerPrefab;
    [SerializeField] private TowerType towerType;

    [SerializeField] private SpriteRenderer wallRenderer;
    [SerializeField] private Color validColor = Color.green;
    [SerializeField] private Color invalidColor = Color.red;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
