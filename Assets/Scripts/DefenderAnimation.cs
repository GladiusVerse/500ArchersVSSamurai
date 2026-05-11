using TMPro.Examples;
using UnityEngine;

public class DefenderController : MonoBehaviour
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

    public void DoShooting()
    {
        anim.SetTrigger("Shooting");
        Debug.Log("Shooting");
    }

    public void Die()
    {
        anim.SetBool("IsDead", true);
    }
    
}