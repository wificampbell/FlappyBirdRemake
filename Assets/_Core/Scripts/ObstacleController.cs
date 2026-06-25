using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    //A variable to find the gameManager script
    private GameManager gameManager;

    private ScoreManager scoreManager;

    //The obstacles box collider
    public BoxCollider2D boxCollider2D;

    //The max left position that an obstacle can be on the screen before it is destroyed 
    public float maxLeft;

    //X coordinate starting position of the obstacle 
    public float startingXPos;

    //Whether or not it is the obstacles first time before hitting the maxleft
    public bool firstRunThrough;

    //Whether or not the obstacle is the top or bottom prefab 
    public bool isTopObstacle;

    private float minTopPos = -1.04f;
    private float maxTopPos = 0.99f;
    private float minBottomPos = -8.57f;
    private float maxBottomPos = -7.0f;


    void Start()
    {
        //Initializations 
        firstRunThrough = true;
        isTopObstacle = gameObject.CompareTag("TopObstacle");
        startingXPos = transform.position.x;
        boxCollider2D = GetComponent<BoxCollider2D>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
        SpawnObstacle();
    }

    //Destroying obstacles based on position and game status
    void Update()
    {
        if (gameManager.restartObstacles)
        {
            Restart();
        }
        //Loops the obstacle 
        else if (transform.position.x < maxLeft)
        {
            firstRunThrough = false;
            SpawnObstacle();
        }

    }

    public void SpawnObstacle()
    {
        if (isTopObstacle)
        {
            transform.position = GetRandomPosTop();
        }
        else
        {
            transform.position = GetRandomPosBottom();
        }
    }

    private Vector3 GetRandomPosTop()
    {
        if (firstRunThrough)
        {
            return new Vector3(startingXPos, Random.Range(minTopPos, maxTopPos), 0);
        }
        else
        {
            return new Vector3(22, Random.Range(minTopPos, maxTopPos), 0);
        }
    }

    private Vector3 GetRandomPosBottom()
    {
        if (firstRunThrough)
        {
            return new Vector3(startingXPos, Random.Range(minBottomPos, maxBottomPos), 0);
        }
        else
        {
            return new Vector3(22, Random.Range(minBottomPos, maxBottomPos), 0);
        }
    }

    public void Restart()
    {
        RestartAllObstacles();
        gameManager.restartObstacles = false;
    }

    public void RestartAllObstacles()
    {
        //Getting all the obstacle controller objects (all the obstacles)
        ObstacleController[] obstacles = FindObjectsByType<ObstacleController>();

        //Sets the firstRunThrough to true and calls the SpawnObstacle method for each obstacle to reset
        foreach (ObstacleController obstacle in obstacles)
        {
            obstacle.firstRunThrough = true;
            obstacle.SpawnObstacle();
        }
    }

}
