using UnityEngine;

public class GroundController : MonoBehaviour
{
    private Vector3 startPos;
    private int speed = 10;
    private float repeatWidth;
    private GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider2D>().size.x / 2;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    //Constantly moving to the left 
    void Update()
    {
        transform.Translate(Vector3.left * Time.deltaTime * speed);

        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
    }

    //Game over if player hits the ground 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.UpdateGameOverStatus(true);
        }
    }
}
