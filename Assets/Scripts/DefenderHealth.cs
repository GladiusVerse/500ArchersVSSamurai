using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DefenderHealth : MonoBehaviour
{
    public int health;
    public int maxHealth = 50;
    public float delayTime = .15f;

    public Bow bow;
    public Slider slider;

    public GameObject popUpDamagePrefab;
    public TMP_Text popUpText;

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
        bow.enabled = false;
        yield return new WaitForSeconds(delayTime);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            bow.enabled = true;
        }
    }
    void Update()
    {
        slider.value = health;
        if(health <= 0)
        {
            Destroy(slider.gameObject);
            Destroy(gameObject);
        }
    }
}