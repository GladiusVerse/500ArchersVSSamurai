using System.Collections;
using Unity.VisualScripting.FullSerializer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    private int health;
    public int maxHealth = 50;
    public float delayTime = .15f;
    public EnemyMovement enemyMovement;
    public Slider slider;
    public GameObject popUpDamagePrefab;
    public TMP_Text popUpText;
    public int pointsWorth = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        slider.maxValue = maxHealth;
        slider.minValue = 0;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        popUpText.text = damage.ToString();
        Instantiate(popUpDamagePrefab, transform.position, Quaternion.identity);
        StartCoroutine(knockbackDelay());
    }

    IEnumerator knockbackDelay()
    {
        enemyMovement.enabled = false;
        yield return new WaitForSeconds(delayTime);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            enemyMovement.enabled = true;
        }
    }
    void Update()
    {
        slider.value = health;
        if(health <= 0)
        {
            ScoreManager.instance.AddScore(pointsWorth);
            Destroy(slider.gameObject);
            Destroy(gameObject);


        }
    }
}
