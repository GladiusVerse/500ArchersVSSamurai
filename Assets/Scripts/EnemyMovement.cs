using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Rigidbody2D enemySm;
    public float speed;
    // Update is called once per frame
    void FixedUpdate()
{
    enemySm.linearVelocity = Vector2.left * speed;
}
}
