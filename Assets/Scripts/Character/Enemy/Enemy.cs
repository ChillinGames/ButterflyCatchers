using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int Score;
    public bool Dead = false;
    public int maxHealth = 100;
    protected int currentHealth;

    public GameObject HitEffect;

    public bool TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (HitEffect != null && currentHealth > 0)
        {
            GameObject hit = Instantiate(HitEffect, transform.position, Quaternion.identity);
            hit.SetActive(true);
        }
        if (currentHealth <= 0)
        {
            Dead = true;
            Death();
            return true;
        }
        return false;
    }

    protected virtual void Death() => Destroy(gameObject);


}
