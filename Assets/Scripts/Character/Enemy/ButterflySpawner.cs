using UnityEngine;

public class ButterflySpawner : EnemySpawner
{
    public ButterflySpawningData Data;
    protected override GameObject CreateObj(Vector2 spawnPosition)
    {
        GameObject spawn = Instantiate(_EnemyPrefab, spawnPosition, Quaternion.identity, transform);
        EnemyButterfly bSpawn = spawn.GetComponent<EnemyButterfly>();
        if (bSpawn != null)
        {
            Globals.eButterflyName _type = Data.GetRandomButterfly();
            bSpawn.Init(_type);
            spawn.name = $"Enemy_{transform.childCount}_{_type}";
        }
        return spawn;
    }
}
