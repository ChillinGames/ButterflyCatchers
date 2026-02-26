using UnityEngine;

public class MovementButterfly : Movement
{
    public float detectionRadius = 3f;
    public LayerMask flowerLayer;
    public float changeDirectionInterval = 2f;
    public float flapHeight = 0.7f;
    public float flapFrequency = 9f;
    public Globals.eAIType AIType;

    private float _directionTimer;
    // private Vector3 _startOffset;
    private float _flapTimer;
    private Vector2 _UnflutteredMovement;


    protected override void ChildStart()
    {
        PickNewDirection();
    }


    private int _Updator;
    Collider2D _flower;
    Collider2D _player;
    private int _FlowerChillTimer;
    private bool _FlowerTime = true;
    private bool _WallTime = false;

    private void RunFromPlayer()
    {
        if (!_WallTime) SetDirectionAndFlutter((Vector2)_player.transform.position, true);
        ResetFlowerTime();
    }

    protected override void ChildUpdate()
    {

        if (Globals.CurrentFrame == _Updator)
        {
            _Updator++;
            if (_Updator > Globals.FramesPerSecond) _Updator = 0;
            if (AIType == Globals.eAIType.PollenatorFear) _player = Physics2D.OverlapCircle(transform.position, detectionRadius, Globals.PlayerLayerMasks());
            if (_FlowerTime) _flower = Physics2D.OverlapCircle(transform.position, detectionRadius, flowerLayer);
            _FlowerChillTimer++;
        }
        if (AIType == Globals.eAIType.PollenatorFear && _player != null)
        {
            RunFromPlayer();
        }
        else if (_flower != null)
        {
            Vector2 targetFlower = (Vector2)_flower.transform.position;
            if (Vector2.Distance(_rigidbody.position, targetFlower) < 0.2f) // at flower
            {
                _vecMovement = Vector2.zero;
                if (_FlowerChillTimer >= (Globals.FramesPerSecond * 30)) ResetFlowerTime();
                _player = Physics2D.OverlapCircle(transform.position, detectionRadius, Globals.PlayerLayerMasks());
                if (_player != null) RunFromPlayer();
            }
            else //move towards found flower
            {
                SetDirectionAndFlutter(targetFlower);
                _FlowerChillTimer = 0;
            }
        }
        else //looking for flower
        {
            _directionTimer -= Time.deltaTime;
            if (_directionTimer <= 0)
            {
                PickNewDirection();
                _directionTimer = changeDirectionInterval;
            }
            Flutter();
            if (_FlowerChillTimer >= (Globals.FramesPerSecond * 30))
            {
                _FlowerChillTimer = 0;
                _FlowerTime = true;
            }
            _WallTime = false;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (AIType == Globals.eAIType.PollenatorFear && _player != null)
        {
            _WallTime = true;
            Vector2 wallNormal = collision.contacts[0].normal;//wall direction
            Vector2 dirA = new Vector2(-wallNormal.y, wallNormal.x); // 90° clockwise
            Vector2 dirB = new Vector2(wallNormal.y, -wallNormal.x); // 90° counter-clockwise

            Vector2 fleeVector = (transform.position - _player.transform.position).normalized;
            float dotA = Vector2.Dot(fleeVector, dirA);
            float dotB = Vector2.Dot(fleeVector, dirB);
            _vecMovement = dotA > dotB ? dirA : dirB;
            _UnflutteredMovement = _vecMovement;
            // Flutter();
        }
        else _UnflutteredMovement = -_UnflutteredMovement;
    }
    void SetDirectionAndFlutter(Vector2 target, bool awayFromTarget = false)
    {
        if (awayFromTarget) _vecMovement = (_rigidbody.position - target).normalized;
        else _vecMovement = (target - _rigidbody.position).normalized;
        _UnflutteredMovement = _vecMovement;
        Flutter();
    }
    void ResetFlowerTime()
    {
        _FlowerTime = false;
        _flower = null;
        _FlowerChillTimer = 0;
    }


    void Flutter()
    {
        _flapTimer += Time.deltaTime * flapFrequency;
        float flapY = Mathf.Sin(_flapTimer) * flapHeight;
        _vecMovement = new Vector2(_UnflutteredMovement.x, _UnflutteredMovement.y + flapY).normalized;
    }

    void PickNewDirection()
    {
        float angle = Random.Range(0f, 360f);
        float x = Mathf.Cos(angle * Mathf.Deg2Rad);
        float y = Mathf.Sin(angle * Mathf.Deg2Rad);
        _vecMovement = new Vector2(x, y).normalized;
        _UnflutteredMovement = _vecMovement;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}