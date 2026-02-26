using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] protected GameObject _EnemyPrefab;
    [SerializeField] private int numberToSpawn = 10;
    [SerializeField] private float spawnRadius = 5f;
    [SerializeField] private Globals.eTileType SpawnTileType;

    [Header("Gizmo Settings")]
    [SerializeField] private Color gizmoColor = Color.red;

    private void Start()
    {
        Globals.EnemySpawners.Add(this);
        SpawnEnemies();
    }

    public void SpawnEnemies()
    {
        for (int i = 0; i < numberToSpawn; i++)
        {
            Vector2 spawnPosition;
            int attempts = 0;
            const int maxAttempts = 20;
            do
            {
                Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
                spawnPosition = (Vector2)transform.position + randomOffset;
                attempts++;
            }
            while (
               SpawnTileType != Globals.eTileType.NA &&
                Assets.i._TileManager.isTileType(spawnPosition) != SpawnTileType &&
                attempts < maxAttempts
            );
            GameObject newEnemy = CreateObj(spawnPosition);
            newEnemy.SetActive(true);
            Globals.ActiveEnemies.Add(newEnemy);
        }
    }

    protected virtual GameObject CreateObj(Vector2 spawnPosition)
    {
        return Instantiate(_EnemyPrefab, spawnPosition, Quaternion.identity, transform);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }

}
