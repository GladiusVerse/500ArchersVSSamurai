using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 25;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<StatueHealth>())
        {
            collision.gameObject.GetComponent<StatueHealth>().TakeDamage(damage);
            
            Destroy(gameObject);
        }
        
        if(collision.gameObject.GetComponent<DefenderHealth>())
        {
            collision.gameObject.GetComponent<DefenderHealth>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
