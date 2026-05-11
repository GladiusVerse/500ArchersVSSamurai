using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using System;

public class StatueHealth : MonoBehaviour
{
    public int health;
    public int maxHealth = 50;
    public Slider slider;
    public GameObject popUpDamagePrefab;
    public TMP_Text popUpText;
    public GameObject GameOverPanel;
    public ScoreManager scoreManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        slider.maxValue = maxHealth;

        Time.timeScale = 1;
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        popUpText.text = damage.ToString();
        Instantiate(popUpDamagePrefab, transform.position, Quaternion.identity);
        Debug.Log("String");
    }
    // Update is called once per frame
    void Update()
    {
        slider.value = health;
        if(health <= 0)
        {
            
            Destroy(slider.gameObject);
            Destroy(gameObject);

            GameOverPanel.SetActive(true);
            

            scoreManager.HighScoreText();

            Debug.Log("GameOverPanel");
            Time.timeScale = 0;
        }


    }
}
