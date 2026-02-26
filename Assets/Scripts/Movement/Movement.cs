using UnityEngine;

public class Movement : MonoBehaviour
{
    // [HideInInspector] public float MAX_WALK_SPEED = 0.06f, MAX_RUN_SPEED = 0.06f, MIN_WALK_SPEED = 0.03f, MIN_RUN_SPEED = 0.03f;

    public float WalkSpeed;
    public float RunSpeed;
    public Transform BasePosition;

    protected Vector2 _vecMovement;
    protected bool _IsRunning = true;
    protected Rigidbody2D _rigidbody;
    private Attack _Attack;
    private bool _IsLeft;

    public Vector2 GetMovement()
    {
        return _vecMovement;
    }
    public bool IsRunning()
    {
        return _IsRunning && _vecMovement.magnitude >= 0.95f;
    }

    public bool IsOrientatedLeft()
    {
        if (_vecMovement.x < 0) _IsLeft = true;
        else if (_vecMovement.x > 0) _IsLeft = false;
        return _IsLeft;
    }

    protected void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _Attack = GetComponent<Attack>();
        ChildStart();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Debug.Log("CRASH!!");
    }

    protected void FixedUpdate()
    {
        if (_Attack != null && _Attack.IsAttacking) return;
        if (_vecMovement != Vector2.zero) MoveObj();
        ChildUpdate();
    }

    protected virtual void ChildStart() { }
    protected virtual void ChildUpdate() { }

    void MoveObj()
    {
        float speed = WalkSpeed;
        if (IsRunning()) speed = RunSpeed;
        if (BasePosition != null) speed *= Assets.i._TileManager.GetTileWalkingSpeed(BasePosition.position);
        _rigidbody.MovePosition((Vector2)transform.position + _vecMovement * speed);
    }
}
