using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;


public class UIManager : MonoBehaviour
{
    //A reference to the Game Over Screen
    public GameObject gameOverScreen;

    //A reference to the Score Counter
    public TextMeshProUGUI scoreCounter;

    //A reference to the Title screen
    public GameObject titleScreen;

    //A reference to the Scores Text
    public TextMeshProUGUI scoresText;

    //A reference to the Instructions Game Object
    public GameObject instructionsText;

    //A reference to the Score Manager Script/GameObject
    private ScoreManager scoreManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverScreen.gameObject.SetActive(false);
        scoreCounter.gameObject.SetActive(false);
        instructionsText.gameObject.SetActive(false);
        //show title screen
        titleScreen.gameObject.SetActive(true);
        scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
    }

    // Update is called once per frame
    void Update()
    {
        //Updating the score  
        scoreCounter.text = "Score: " + scoreManager.GetScore();
    }

    public void StartGame()
    {
        titleScreen.gameObject.SetActive(false);
        scoreCounter.gameObject.SetActive(true);
        instructionsText.gameObject.SetActive(true);
    }

    public void hideInstructions()
    {
        instructionsText.gameObject.SetActive(false);
    }

    //Write score summary once game is over 
    public void GameOver()
    {
        scoresText.text = "Score: " + scoreManager.GetScore() + "\nHighscore: " + scoreManager.GetHighscore();
        gameOverScreen.gameObject.SetActive(true);

    }

    public void RestartGame()
    {
        //Screen and game over status resetting
        gameOverScreen.gameObject.SetActive(false);
        scoreCounter.gameObject.SetActive(true);
        instructionsText.gameObject.SetActive(true);
    }

}
