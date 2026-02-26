using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class TileManager : MonoBehaviour
{
    [SerializeField] private Tilemap _Tilemap;
    [SerializeField] private List<TileDataLocal> _TileData;


    private Dictionary<TileBase, TileDataLocal> dataFromTiles;

    void Awake()
    {
        dataFromTiles = new Dictionary<TileBase, TileDataLocal>();
        if (_TileData.Count > 0)
        {
            foreach (var tileData in _TileData)
            {
                foreach (var tile in tileData.Tiles)
                {
                    dataFromTiles.Add(tile, tileData);
                }
            }
        }
    }

    private void Update()
    {
        // Vector2 MousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        // Vector3Int gridPosition = _Tilemap.WorldToCell(MousePosition);
        // Debug.Log(MousePosition + " = MousePosition, " + _Tilemap.GetTile(gridPosition));
    }

    public Globals.eTileType isTileType(Vector2 worldPosition) => dataFromTiles[getTile(worldPosition)].Type;
    public float GetTileWalkingSpeed(Vector2 worldPosition) => dataFromTiles[getTile(worldPosition)].speedModifier;
    private TileBase getTile(Vector2 worldPosition) => _Tilemap.GetTile(_Tilemap.WorldToCell(worldPosition));
}
