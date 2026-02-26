using Unity.Mathematics;
using UnityEngine;

public class ParticleTrail : MonoBehaviour
{
    public Transform butterfly;
    private Vector3 lastPosition;

    void Start()
    {
        butterfly = GetComponentInParent<Transform>();
        lastPosition = butterfly.position;
    }

    void Update()
    {
        Vector3 movement = butterfly.position - lastPosition;
        float angle = Mathf.Atan2(-movement.y, -movement.x) * Mathf.Rad2Deg;

        if (movement != Vector3.zero) transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward); // Negative to emit backward
        lastPosition = butterfly.position;
    }

}
