using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{

    //A reference to the player game object 
    private PlayerController playerController;

    //Whether the Start Button has been pressed or not
    public bool gameStarted = false;

    //Whether the game is over/aka if the player has hit an obstacle
    public bool gameOver;

    public bool startButtonPressed = false;

    private ScoreManager scoreManager;
    private UIManager uiManager;

    public bool restartObstacles;

    private float gravityScale = 1.4f; 


    void Start()
    {
        UpdateGameOverStatus(false);
        scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
        uiManager = GameObject.Find("UIManager").GetComponent<UIManager>();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        if (startButtonPressed && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)))
        {
            UpdateGameStartedStatus(true);
            uiManager.hideInstructions();
            playerController.updateGravityScale(gravityScale);
        }
    }

    //Starting the game once player hits the "Start Game" Button
    public void StartGame()
    {
        startButtonPressed = true;
        playerController.StartGame();
        uiManager.StartGame();
    }


    //Updates the value of gameOver to determine if the game has ended or not
    public void UpdateGameOverStatus(bool newGameStatus)
    {
        gameOver = newGameStatus;

        if (gameOver)
        {
            GameOver();
        }
    }

    public void UpdateGameStartedStatus(bool newGameStatus)
    {
        gameStarted = newGameStatus;
    }

    //Shows the game over screen and hides player once game is over 
    public void GameOver()
    {
        playerController.GameOver();
        scoreManager.GameOver();
        uiManager.GameOver();
        restartObstacles = true;
    }

    //Resets values to restart the game 
    public void RestartGame()
    {
        UpdateGameOverStatus(false);
        UpdateGameStartedStatus(false);

        playerController.RestartGame();
        scoreManager.RestartGame();
        uiManager.RestartGame();

        StartGame();
    }
}
