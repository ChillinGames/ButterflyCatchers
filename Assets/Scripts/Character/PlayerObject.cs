using UnityEngine;

public class PlayerObject : MonoBehaviour {
    MovementPlayer _Movement;
    Attack _Attack;
    AnimatorPlayer _Animator;
    PlayerStats _PlayerStats;

    void Start() {
        _Movement = GetComponent<MovementPlayer>();
        _Attack = GetComponent<Attack>();
        _Animator = GetComponent<AnimatorPlayer>();
        _PlayerStats = GetComponentInParent<PlayerStats>();
    }
    public void LoadCharBase() {
        if (_Animator == null) Start();
        _Animator.RefreshFrames();
        PlayerRuntimeStats curr = _PlayerStats.CurrentStats;
        if (curr == null) return;

        float run01 = curr.Run01();
        float swing01 = curr.Swing01();
        float range01 = curr.Range01();
        float CBaura = curr.Aura01();
        float CBluck = curr.Luck01();

        // run
        _Movement.ApplyRunStat01(run01, _PlayerStats.MIN_RUN_SPEED, _PlayerStats.MAX_RUN_SPEED);
        _Animator.ApplyWalkSpeed01(run01);
        // swing speed
        _Animator.ApplyAttackSpeed01(swing01);
        // range
        _Animator.ApplyRange01(range01);
        _Attack.ApplyRange01(range01);
        // aura
        // luck
    }

}
