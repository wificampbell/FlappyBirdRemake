using UnityEngine;

public class ObjectScoreManager : MonoBehaviour
{

    private bool scoreAlreadyUpdated;

    private float scoreIncrement = 0.5f; 

    private ScoreManager scoreManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            scoreManager.UpdateScore(scoreIncrement);
        }
    }

}
