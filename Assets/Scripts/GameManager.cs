
  using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class HighScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
   


    public Text highScoreText;
    public Text AmmoText;
    private int score = 0;
    private int highScore = 0;
    private int Ammo;
    
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateUI();

       
       
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = $"Score: {score}";
       

    }

    public void ResetHighScore()
    {
        highScore = 0;
        PlayerPrefs.SetInt("HighScore", highScore);
        UpdateUI();
    }
}