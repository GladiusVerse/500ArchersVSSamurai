using UnityEngine;

public class SamuraiController : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float speed = Mathf.Abs(rb.linearVelocity.x);
        anim.SetFloat("Speed", speed);
    }

    public void DoAttack()
    {
        anim.SetTrigger("Attack");
    }

    public void Die()
    {
        anim.SetBool("IsDead", true);
    }
}