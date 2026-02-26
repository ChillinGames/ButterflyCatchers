using System;
using Unity.VisualScripting;
using UnityEngine;

public class AnimatorBase : MonoBehaviour {

    [NonSerialized] protected const int MAX_FPS = 24, MIN_FPS = 6;
    protected int _CurrentFrameIndex;
    protected Sprite[] _FramesCurrent;

    protected Sprite[] _FramesIdle;
    protected Sprite[] _FramesWalk;
    protected Sprite[] _FramesRun;
    protected Sprite[] _FramesAttack;
    protected Sprite[] _FramesNet;

    protected int _AttackHitFrame = 4;
    public int FrameSpeed_Attack = 12;
    public int FrameSpeed_Walk = 12;

    protected Movement _Movement;
    protected SpriteRenderer _SpriteRenderer;
    protected SpriteRenderer _NetSpriteRenderer;
    protected Attack _Attack;

    private Action _unsubscribeTick; // unsubscribe for the animation tick
    private float _currentTickHz = 12f; // current animation tick rate


    protected void Start() {

        _SpriteRenderer = GetComponent<SpriteRenderer>();
        _Movement = GetComponent<Movement>();
        _Attack = GetComponent<Attack>();

        if (_NetSpriteRenderer == null && _SpriteRenderer != null) InitNetRender();

        _CurrentFrameIndex = 0;
        ChildStart();
        _FramesCurrent = _FramesIdle;
        if (_FramesCurrent != null && _FramesCurrent.Length < 2) Debug.Log(gameObject.name + " needs more idle frames");

        // immediately set initial sprite without waiting for first tick
        if (_SpriteRenderer != null && _FramesCurrent != null && _FramesCurrent.Length > 0) _SpriteRenderer.sprite = _FramesCurrent[_CurrentFrameIndex];

        // Subscribe to dynamic tick rate for animation logic
        if (Assets.i != null) _unsubscribeTick = Assets.i.SubscribeHz(OnTickRate, _currentTickHz);
    }

    // Called at the current tick rate via SubscribeHz
    private void OnTickRate() {
        ChildUpdate();

        // Update sprite set based on state
        Sprite[] nextSprites = _FramesIdle;
        if (_Attack != null && _Attack.IsAttacking && _FramesAttack.Length > 0) {
            nextSprites = _FramesAttack;
        }
        else if (_FramesWalk != null && _FramesWalk.Length > 0) {
            Vector2 vecMovement = _Movement.GetMovement();
            if (vecMovement.x != 0 || vecMovement.y != 0) {
                if (_Movement.IsRunning() && _FramesRun.Length > 0) nextSprites = _FramesRun;
                else nextSprites = _FramesWalk;
            }
            else nextSprites = _FramesIdle;

            _SpriteRenderer.flipX = _Movement.IsOrientatedLeft();
            if (_NetSpriteRenderer != null) _NetSpriteRenderer.flipX = _SpriteRenderer.flipX;
        }

        // Only reset frame index if sprite set changed
        if (_FramesCurrent != nextSprites) {
            _FramesCurrent = nextSprites;
            _CurrentFrameIndex = 0;
        }

        // Handle attack hit and end
        if (_Attack != null && _Attack.IsAttacking && _FramesAttack.Length > 0) {
            if (_CurrentFrameIndex == _AttackHitFrame) _Attack.AttackHit();
            if (_CurrentFrameIndex == _FramesAttack.Length - 1) _Attack.IsAttacking = false;

            // Sync slash animation with attack frames
            if (_NetSpriteRenderer != null && _FramesNet != null && _FramesNet.Length > 0) {
                _NetSpriteRenderer.sprite = _FramesNet[_CurrentFrameIndex];
            }
        }
        else if (_NetSpriteRenderer != null) _NetSpriteRenderer.sprite = null;


        // Display current frame and advance by 1 per tick
        if (_FramesCurrent != null && _FramesCurrent.Length > 0) {
            _SpriteRenderer.sprite = _FramesCurrent[_CurrentFrameIndex];
            _CurrentFrameIndex = (_CurrentFrameIndex + 1) % _FramesCurrent.Length;
        }
        // if (gameObject.name != "PlayerObj") Debug.Log(gameObject.name + " _CurrentFrameIndex " + _CurrentFrameIndex);
    }



    // Change the animation tick rate dynamically; unsubscribes old and resubscribes at new Hz
    protected void ChangeTickHz(float newHz) {
        if (Mathf.Approximately(_currentTickHz, newHz)) return; // no change needed

        _currentTickHz = newHz;
        // Unsubscribe from old rate
        try { _unsubscribeTick?.Invoke(); }
        catch (Exception ex) { Debug.Log(gameObject.name + " ChangeTickHz unsubscribe threw: " + ex); }

        // Subscribe at new rate
        _unsubscribeTick = Assets.i.SubscribeHz(OnTickRate, _currentTickHz);
        // if (gameObject.name != "PlayerObj") Debug.Log(gameObject.name + " ChangeTickHz " + _currentTickHz);
    }
    private void OnDisable() {
        try { _unsubscribeTick?.Invoke(); }
        catch (Exception ex) { Debug.Log(gameObject.name + " _unsubscribeTick.Invoke threw: " + ex); }
        _unsubscribeTick = null;
    }


    protected virtual void ChildStart() { }
    protected virtual void ChildUpdate() { }

    public void SetRangeScale(float scale) { if (_NetSpriteRenderer != null) _NetSpriteRenderer.transform.localScale = Vector3.one * scale; }

    private void InitNetRender() {
        GameObject netObject = new GameObject("NetSprite");
        netObject.transform.SetParent(transform, false);
        _NetSpriteRenderer = netObject.AddComponent<SpriteRenderer>();
        // Copy render settings so it matches the main sprite layer/look.
        _NetSpriteRenderer.material = _SpriteRenderer.material;
        _NetSpriteRenderer.color = _SpriteRenderer.color;
        _NetSpriteRenderer.sortingLayerID = _SpriteRenderer.sortingLayerID;
        _NetSpriteRenderer.sortingOrder = _SpriteRenderer.sortingOrder + 1;
        _NetSpriteRenderer.flipX = _SpriteRenderer.flipX;
    }

}
