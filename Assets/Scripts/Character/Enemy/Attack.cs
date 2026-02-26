using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : MonoBehaviour {
    public Transform attackPoint;
    public Vector2 attackRange;
    private Vector2 _baseAttackRange;
    private float _rangeScale = 0f;
    public bool IsAttacking = false;

    private Vector2 _MinAttackRange = new Vector2(2f, 0.7f);
    private Vector2 _MaxAttackRange = new Vector2(10.5f, 4f);

    private PlayerStats _Stats;
    void Start() {
        InputActionMap inputActions = this.GetComponentInParent<InputManager>().PlayerActionMap;
        inputActions.FindAction("Attack").performed += ctx => IsAttacking = true;
        _Stats = GetComponentInParent<PlayerStats>();
        _baseAttackRange = attackRange; // Store base range for scaling
    }

    public void SetRangeScale(float scale) {
        _rangeScale = Mathf.Clamp01(scale);
        attackRange = Vector2.Lerp(_MinAttackRange, _MaxAttackRange, _rangeScale);
    }

    public void ApplyRange01(float range01) {
        SetRangeScale(range01);
    }

    public void AttackStart() => IsAttacking = true;
    public void AttackHit() {
        // Debug.Log(gameObject.name + " AttackHit");
        Vector2 attackCenter = GetAttackCenter();
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackCenter, attackRange, 0);
        foreach (Collider2D collider in hitEnemies) {
            Enemy enemy = collider.GetComponent<Enemy>();
            if (enemy != null && !enemy.Dead) {
                bool killed = enemy.TakeDamage(100);
                if (killed) _Stats.AddMoney(enemy.Score);
            }
            MovementPlayer player = collider.GetComponentInParent<MovementPlayer>();
            if (player != null) {
                Vector2 boopDirection = (collider.transform.position - transform.position).normalized;
                float boopStrength = 0.5f; // tweak this value for softness
                player.Boop(boopDirection * boopStrength);
            }
        }
    }

    private Vector2 GetAttackCenter() {
        return (Vector2)attackPoint.position + Vector2.up * _rangeScale;
    }


    void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Vector2 attackCenter = GetAttackCenter();
        Gizmos.DrawWireCube(attackCenter, attackRange);

        // Optional: Perform the OverlapCircleAll and draw the found colliders
        Collider2D[] hitColliders = Physics2D.OverlapBoxAll(attackCenter, attackRange, 0);
        foreach (Collider2D hitCollider in hitColliders) {
            Gizmos.color = Color.green; // Change color for hit colliders
            Gizmos.DrawWireCube(hitCollider.bounds.center, hitCollider.bounds.size);
        }
    }
}
