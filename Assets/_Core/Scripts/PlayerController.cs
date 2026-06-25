using UnityEngine;

public class PlayerController : MonoBehaviour
{

    //A variable to find the gameManager script
    private GameManager gameManager;

    //The player's rigidbody component 
    private Rigidbody2D playerRb;

    //The upward force multiplier for when the player jumps 
    public float jumpForce = 10.0f;

    //The starting position of the player
    private Vector3 startPos = new Vector3(-11, -4, 0);

    //The max top position the player can go to
    public float maxTop;

    //The max bottom position the player can go to
    public float maxBottom;

    private float floatAngle = 16; 

    void Start()
    {
        gameObject.SetActive(false);

        //Initializations and setting the starting position 
        playerRb = GetComponent<Rigidbody2D>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        //Players position and rotation 
        transform.position = startPos;
        transform.eulerAngles = new Vector3(0, 0, 0);

    }

    //Show player and update gravity scale to 0
    public void StartGame()
    {
        gameObject.SetActive(true);
        updateGravityScale(0.0f);
    }

    public void updateGravityScale(float newGravity)
    {
        playerRb.gravityScale = newGravity;
    }

    void Update()
    {
        if (gameManager.gameStarted)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                //Sets vertical celocity to jumpforce to allow smooth jump/upward movement 
                playerRb.linearVelocity = Vector2.up * jumpForce;
                playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); 
            }

            //Managing player turns 
            if (playerRb.linearVelocity.y > 0)
            {
                transform.eulerAngles = new Vector3(0, 0, floatAngle); // make variables , right now these are magical numbers 
            }
            else if (playerRb.linearVelocity.y < 0)
            {
                transform.eulerAngles = new Vector3(0, 0, -floatAngle);
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
        }

    }

    void OnCollisionEnter2D(Collision2D other)
    {
        //If the player collided with an obstacle, game over
        if (other.gameObject.CompareTag("TopObstacle") || other.gameObject.CompareTag("BottomObstacle"))
        {
            gameObject.SetActive(false);
            gameManager.UpdateGameOverStatus(true);
            //When player collides, it keeps its rotation of 0
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }

    public void GameOver()
    {
        gameObject.SetActive(false);
    }

    public void RestartGame()
    {
        transform.position = startPos;
        transform.eulerAngles = new Vector3(0, 0, 0);
        gameObject.SetActive(true);

    }

}



/*
    1. ForceMode.Impulse - adds an instant force to the rigid body while taking the 
       mass into consideration but not time frames

*/
