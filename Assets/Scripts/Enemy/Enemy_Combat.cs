using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    private int damage = 1;
    public Transform attackPoint;
    public float weaponRange = 1.2f;
    public float knockbackForce;
    public float stunTime;
    public LayerMask playerLayers;

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayers);

        foreach (Collider2D hit in hits)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>();
            PlayerMovements movement = hit.GetComponent<PlayerMovements>();

            if (health != null)
                health.ChangeHealth(-damage);

            if (movement != null)
                movement.Knockback(transform, knockbackForce, stunTime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}