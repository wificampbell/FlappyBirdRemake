using UnityEngine;

public class Glide : MonoBehaviour
{

    //A variable to find the gameManager script
    private GameManager gameManager;

    //The speed at which the obstacles will glide 
    public float speed = 10f;


    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        //As long as the game has started and the game is not over, glide to the left
        if (!gameManager.gameOver && gameManager.gameStarted)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed); 
        }
    }
}
