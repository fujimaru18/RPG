using System.Collections;
using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    private int facingDirection = 1; //1:right -1:left
    private bool isKnockedBack;
    public bool isShooting;
    public Player_Combat player_Combat;

    void Update()
    {
        if (Input.GetButtonDown("Slash_1"))
        {
            player_Combat.Attack("Slash_1");
        }
        if (Input.GetButtonDown("Slash_2"))
        {
            player_Combat.Attack("Slash_2");
        }
    }

    //FixedUpdate is called 50x frame
    void FixedUpdate()
    {
        if (isShooting == true)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else if (isKnockedBack == false)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            if (horizontal > 0 && transform.localScale.x < 0) //moving right but facing left
            {
                Flip();
            }
            else if (horizontal < 0 && transform.localScale.x > 0) //moving left but facing right
            {
                Flip();
            }

            anim.SetFloat("Horizontal", Mathf.Abs(horizontal));
            anim.SetFloat("Vertical", Mathf.Abs(vertical));

            rb.linearVelocity = new Vector2(horizontal, vertical).normalized * StatsManager.instance.speed;
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    public void Knockback(Transform enemy, float force, float stuntime)
    {
        isKnockedBack = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.linearVelocity = direction * force;
        StartCoroutine(KnockBackCounter(stuntime));
    }

    IEnumerator KnockBackCounter(float stuntime)
    {
        yield return new WaitForSeconds(stuntime);
        isKnockedBack = false;
    }
}