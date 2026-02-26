using UnityEngine;
using static Globals;

[CreateAssetMenu(fileName = "ButterflySpawningData", menuName = "Scriptable Objects/Spawner/Butterfly")]
public class ButterflySpawningData : ScriptableObject
{

    public ButterflyWeight[] ButterflyWeights;

    public eButterflyName GetRandomButterfly()
    {
        int totalWeight = 0;
        foreach (var fw in ButterflyWeights)
            totalWeight += fw.Weight;
        int randomValue = Random.Range(0, totalWeight);
        foreach (var fw in ButterflyWeights)
        {
            if (randomValue < fw.Weight)
                return fw.Butterfly;
            randomValue -= fw.Weight;
        }
        return eButterflyName.NA;
    }
}

[System.Serializable]
public struct ButterflyWeight
{
    public eButterflyName Butterfly;
    [Range(0, 100)]
    public int Weight; // Percentage chance (0–100)
}

