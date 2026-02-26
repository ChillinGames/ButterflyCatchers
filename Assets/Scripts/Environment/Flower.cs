using UnityEngine;

public class Flower : MonoBehaviour
{

    public Transform BasePosition;
    // public Globals.eFlowerName NameFlower;
    private SpriteRenderer _SpriteRenderer;
    void Start()
    {
        if (_SpriteRenderer == null) _SpriteRenderer = GetComponent<SpriteRenderer>();
        if (_SpriteRenderer.sprite == null)
        {
            Globals.eFlowerName randomFlower = (Globals.eFlowerName)Random.Range(1, System.Enum.GetValues(typeof(Globals.eFlowerName)).Length);
            _SpriteRenderer.sprite = GetSprite(randomFlower);
        }
        transform.position += new Vector3(0f, 0.5f, 0f);
    }

    public void SetType(Globals.eFlowerName flowerToSpawn)
    {
        if (_SpriteRenderer == null) _SpriteRenderer = GetComponent<SpriteRenderer>();
        _SpriteRenderer.sprite = GetSprite(flowerToSpawn);
    }

    Sprite GetSprite(Globals.eFlowerName name)
    {
        switch (name)
        {
            case Globals.eFlowerName.Rose:
                return Assets.i.Rose;
            case Globals.eFlowerName.Tulip:
                return Assets.i.Tulip;
            case Globals.eFlowerName.Sunflower:
                return Assets.i.Sunflower;
            case Globals.eFlowerName.Daisy:
                return Assets.i.Daisy;
            case Globals.eFlowerName.Lily:
                return Assets.i.Lily;
            case Globals.eFlowerName.Dahlia:
                return Assets.i.Dahlia;
            case Globals.eFlowerName.Lavender:
                return Assets.i.Lavender;
            case Globals.eFlowerName.Iris:
                return Assets.i.Iris;
            default:
                return null;

        }
    }
}
