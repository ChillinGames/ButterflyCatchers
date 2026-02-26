using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementPlayer : Movement {


    protected override void ChildStart() {
        InputActionMap inputActions = this.GetComponentInParent<InputManager>().PlayerActionMap;
        inputActions.FindAction("Move").performed += ctx => _vecMovement = ctx.ReadValue<Vector2>();
        inputActions.FindAction("Move").canceled += ctx => _vecMovement = Vector2.zero;
        inputActions.FindAction("Sprint").performed += ctx => _IsRunning = !_IsRunning;
    }
    public void Boop(Vector2 boopVector) {
        _rigidbody.MovePosition((Vector2)transform.position + boopVector);
    }
    public void OnScreenMove() {
        if (Globals.GameState != Globals.eGameState.InGame) _vecMovement = Vector2.zero;
        else _vecMovement = Globals.OnScreenStickMove;
    }

    public void ApplyRunStat01(float run01, float minRunSpeed, float maxRunSpeed) {
        RunSpeed = Mathf.Lerp(minRunSpeed, maxRunSpeed, Mathf.Clamp01(run01));
    }
}

