using UnityEngine;
using UnityEngine.Events;

public class OnScreenJoyStick : MonoBehaviour
{
    Vector2 startpos;

    public UnityEvent Moving;

    void Start()
    {
        startpos = transform.position;
    }

    void Update()
    {
        Globals.OnScreenStickMove = ((Vector2)transform.position - startpos).normalized;
        Moving.Invoke();
    }
}
