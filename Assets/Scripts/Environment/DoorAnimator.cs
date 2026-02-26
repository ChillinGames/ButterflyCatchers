using UnityEngine;

public class DoorAnimator : MonoBehaviour
{
    public enum DoorType
    {
        SlideLeft,
        SlideRight
    }
    public Transform Door;
    public DoorType CurType;

    private Vector2 _StartLocal;
    void Start()
    {
        // spriteRenderer = GetComponent<SpriteRenderer>();
        _StartLocal = Door.position;
    }


    public void ToggleDoor(bool open)
    {
        if (open)
        {
            if (CurType == DoorType.SlideRight) Door.position = new Vector2(_StartLocal.x + 1, _StartLocal.y);
            if (CurType == DoorType.SlideLeft) Door.position = new Vector2(_StartLocal.x - 1, _StartLocal.y);
        }
        else Door.position = _StartLocal;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player")) ToggleDoor(true);
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player")) ToggleDoor(false);
    }

}
