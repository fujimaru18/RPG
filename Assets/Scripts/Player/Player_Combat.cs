using UnityEngine;
public class Player_Combat : MonoBehaviour
{
    public Transform attackPoint;
    public LayerMask ememyLayers;
    public StatsUI statsUI;
    public Animator anim;
    public float cooldown = 1;
    private float timer;

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }
    public void Attack(string animationName)
    {
        if (timer <= 0)
        {
            anim.SetBool("isAttacking", true);
            anim.Play(animationName);
            timer = cooldown;
        }
    }
    public void DealDamage()
    {
        statsUI.UpdateDamage();
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.instance.weaponRange, ememyLayers);
        foreach (Collider2D enemy in enemies)
        {
            if (enemy.isTrigger) continue;
            {
                enemy.GetComponent<EnemyHealth>().ChangeHealth(-StatsManager.instance.damage);
                enemy.GetComponent<Enemy_Knockback>().Knockback(transform, StatsManager.instance.knockbackForce, StatsManager.instance.knockbackTime, StatsManager.instance.stunTime);
            }
        }
    }

    public void FinishAttacking()
    {
        anim.SetBool("isAttacking", false);
    }

    private void OnDrawGizmosSelected()
    {
        if (!attackPoint) return;

        float range = 1f;

        if (StatsManager.instance != null)
            range = StatsManager.instance.weaponRange;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, range);
    }
}

