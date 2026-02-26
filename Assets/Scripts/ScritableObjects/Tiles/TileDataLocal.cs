using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TileData", menuName = "Scriptable Objects/TileData")]
public class TileDataLocal : ScriptableObject
{
    public TileBase[] Tiles;
    public Globals.eTileType Type;
    public float speedModifier = 1f;

}
