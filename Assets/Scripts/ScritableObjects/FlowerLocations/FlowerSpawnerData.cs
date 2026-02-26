using UnityEngine;
using static Globals;

[CreateAssetMenu(fileName = "FlowerSpawner", menuName = "Scriptable Objects/Spawner/Flower")]
public class FlowerSpawnerData : ScriptableObject
{
    public FlowerWeight[] FlowerWeights;

    public eFlowerName GetRandomFlower()
    {
        int totalWeight = 0;
        foreach (var fw in FlowerWeights)
            totalWeight += fw.Weight;
        int randomValue = Random.Range(0, totalWeight);
        foreach (var fw in FlowerWeights)
        {
            if (randomValue < fw.Weight)
                return fw.Flower;
            randomValue -= fw.Weight;
        }
        return eFlowerName.NA;
    }
}

[System.Serializable]
public struct FlowerWeight
{
    public eFlowerName Flower;
    [Range(0, 100)]
    public int Weight; // Percentage chance (0–100)
}

