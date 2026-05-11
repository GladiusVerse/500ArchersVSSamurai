using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public int currentScore;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ChangeScore(int points)
    {
        currentScore += points;
        scoreText.text = currentScore.ToString();
    }
    public static ScoreManager instance;

    public int score;
    void Awake()
    {
        instance = this;
    }

    public void AddScore(int points)
    {
        currentScore += points;
        scoreText.text = "" + currentScore;

        Debug.Log("AddScore");
    }


    // Update is called once per frame

    public void HighScoreText()
    {
        if(PlayerPrefs.HasKey("SavedHighScore"))
        {
            if(currentScore > PlayerPrefs.GetInt("SavedHighScore"))
            {
                PlayerPrefs.SetInt("SavedHighScore", currentScore);
            }
        }
        else
        {
            PlayerPrefs.SetInt("SavedHighScore", currentScore);
        }

        finalScoreText.text = currentScore.ToString();
        highScoreText.text = PlayerPrefs.GetInt("SavedHighScore").ToString();

        
    }

    

}
