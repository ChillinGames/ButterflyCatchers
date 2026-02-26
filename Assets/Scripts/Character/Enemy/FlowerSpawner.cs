using UnityEngine;

public class FlowerSpawner : EnemySpawner
{
    public FlowerSpawnerData Data;

    protected override GameObject CreateObj(Vector2 spawnPosition)
    {
        GameObject spawn = Instantiate(_EnemyPrefab, spawnPosition, Quaternion.identity, transform);
        Flower fSpawn = spawn.GetComponent<Flower>();
        if (fSpawn != null) //fSpawn.SetType(Data.GetRandomFlower());
        {
            Globals.eFlowerName _type = Data.GetRandomFlower();
            fSpawn.SetType(_type);
            spawn.name = $"Enemy_{transform.childCount}_{_type.ToString()}";
        }
        return spawn;
    }
}

