using UnityEngine;

[CreateAssetMenu(fileName = "ButterflyStats", menuName = "Scriptable Objects/Enemy/Butterfly")]
public class ButterflyStats : ScriptableObject
{
    public Globals.eButterflyName Type;
    public float SpeedMod;
    public bool Particles;
    public Material SpriteMaterial;
    public Globals.eAIType AIType;
    public int Score;
}
