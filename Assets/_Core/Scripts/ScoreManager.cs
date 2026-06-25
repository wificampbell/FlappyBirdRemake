using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    //The player's score
    public float score = 0;

    //The player's overall highest score
    public float highestScore = 0;


    void Start()
    {
        score = 0;

    }

    public float GetScore()
    {
        return score;
    }

    public float GetHighscore()
    {
        return highestScore;
    }

    public void UpdateScore(float addedScore)
    {
        score += addedScore;
    }

    public void GameOver()
    {
        //Updating high score 
        if (score > highestScore)
        {
            highestScore = score;
        }
    }

    public void RestartGame()
    {
        score = 0;
    }


}